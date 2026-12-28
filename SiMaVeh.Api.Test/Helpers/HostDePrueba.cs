using Lamar.Microsoft.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Extensions;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain;
using SiMaVeh.Domain.BusinessLogic.Entities;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test.Helpers
{
    /// <summary>
    /// Host en memoria con la misma configuracion que Program: contenedor Lamar con los registries reales
    /// (Api, Domain, DataAccess), seguridad (<see cref="ServiceCollectionSeguridadExtension.AgregarSeguridad"/>),
    /// MVC/OData y validacion (<see cref="ServiceCollectionApiExtension.AgregarApi"/>) y el mismo pipeline
    /// (<see cref="ApplicationBuilderExtension.UsarPipelineApi"/>). Las bases (dominio e Identity) son EF InMemory,
    /// vacias y propias de cada host. No usa PostgreSQL, no aplica migraciones ni redirige a HTTPS.
    /// </summary>
    public static class HostDePrueba
    {
        /// <summary>
        /// Clave de firma de los tokens en los tests.
        /// </summary>
        public const string ClaveJwt = "clave-de-prueba-para-los-tokens-jwt-de-simaveh";

        /// <summary>
        /// Crea e inicia el host.
        /// </summary>
        /// <param name="configuracion">Valores de configuracion adicionales o que reemplazan a los de prueba (null borra la clave).</param>
        /// <param name="entorno">Entorno del host (por defecto Production, como el HostBuilder).</param>
        /// <param name="servicios">Registros que reemplazan a los reales (ej. un servicio que falla), o null.</param>
        /// <param name="raizWeb">Carpeta wwwroot (el front compilado), o null si la API no lo sirve.</param>
        public static async Task<IHost> CrearAsync(IDictionary<string, string> configuracion = null, string entorno = null,
            Action<IServiceCollection> servicios = null, string raizWeb = null)
        {
            var edmModel = new SiMaVehODataModelBuilder(new EntityTypeGetter()).GetEdmModel();
            var sufijo = Guid.NewGuid().ToString();
            var valores = new Dictionary<string, string> { [$"{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}"] = ClaveJwt };
            foreach (var (clave, valor) in configuracion ?? new Dictionary<string, string>())
            {
                valores[clave] = valor;
            }

            var builder = new HostBuilder();
            if (entorno != null)
            {
                builder.UseEnvironment(entorno);
            }

            return await builder
                .UseLamar((_, registry) =>
                {
                    registry.IncludeRegistry<ApiRegistry>();
                    registry.IncludeRegistry<DomainRegistry>();
                    registry.IncludeRegistry<DataAccessRegistry>();
                })
                .ConfigureAppConfiguration(c => c.AddInMemoryCollection(valores))
                .ConfigureWebHost(web => (raizWeb == null ? web : web.UseWebRoot(raizWeb))
                    .UseTestServer()
                    .ConfigureServices((contexto, services) =>
                    {
                        services.AddDbContext<SiMaVehContext>(o => o
                            .UseLazyLoadingProxies()
                            .UseInMemoryDatabase($"dominio-{sufijo}"));
                        //InMemory no tiene transacciones: se ignoran (ServicioCuentas usa una al modificar cuentas).
                        services.AddDbContext<SiMaVehIdentidadContext>(o => o
                            .UseInMemoryDatabase($"identidad-{sufijo}")
                            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
                        services.AgregarSeguridad(contexto.Configuration);
                        services.AgregarAvisos(contexto.Configuration);
                        services.AgregarOperacion(contexto.Configuration);
                        //Fuera de la API, los controllers no se descubren solos: se registran sus ensamblados como application parts.
                        //El MetadataController de OData vive en su propio ensamblado y hay que registrarlo para que $metadata responda.
                        services.AgregarApi(edmModel)
                            .AddApplicationPart(typeof(ApiRegistry).Assembly)
                            .AddApplicationPart(typeof(Microsoft.AspNetCore.OData.Routing.Controllers.MetadataController).Assembly);
                        servicios?.Invoke(services);
                    })
                    .Configure(app => app.UsarPipelineApi()))
                .StartAsync(TestContext.Current.CancellationToken);
        }

        /// <summary>
        /// Ejecuta la inicializacion de Identity (roles y administrador inicial), como al iniciar la API.
        /// </summary>
        public static async Task InicializarIdentidadAsync(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IInicializadorIdentidad>().InicializarAsync();
        }

        /// <summary>
        /// Crea un Usuario del dominio (sin restriccion de alcance: fuera de un pedido HTTP) y devuelve su Id.
        /// </summary>
        public static async Task<long> CrearUsuarioAsync(this IHost host, string nombre = "Ana")
        {
            using var scope = host.Services.CreateScope();
            var usuario = new Usuario { Nombre = nombre, Apellido = "Prueba", NumeroDocumento = Guid.NewGuid().ToString("N")[..8] };
            await scope.ServiceProvider.GetRequiredService<IRepository<Usuario, long>>().AddAsync(usuario);
            return usuario.Id;
        }

        /// <summary>
        /// Ejecuta una accion sobre el contexto del dominio, sin restriccion de alcance (para preparar datos o verificar).
        /// </summary>
        public static async Task<T> EnDominioAsync<T>(this IHost host, Func<SiMaVehContext, Task<T>> accion)
        {
            using var scope = host.Services.CreateScope();
            return await accion(scope.ServiceProvider.GetRequiredService<SiMaVehContext>());
        }

        /// <summary>
        /// Crea una cuenta real con los roles indicados (sin contrasena) y devuelve un token para ella, sin pasar por el
        /// login. Tiene que ser una cuenta existente: la API rechaza tokens de cuentas inexistentes o con otro security stamp.
        /// </summary>
        /// <param name="host">Host.</param>
        /// <param name="usuarioId">Usuario del dominio vinculado (el alcance de los datos propios), o null.</param>
        /// <param name="roles">Roles de la cuenta.</param>
        private static async Task<string> TokenAsync(this IHost host, long? usuarioId, params string[] roles)
        {
            await host.InicializarIdentidadAsync();
            using var scope = host.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
            var cuenta = new Cuenta { UserName = $"prueba-{Guid.NewGuid():N}", UsuarioId = usuarioId };
            await userManager.CreateAsync(cuenta);
            foreach (var rol in roles)
            {
                await userManager.AddToRoleAsync(cuenta, rol);
            }

            return scope.ServiceProvider.GetRequiredService<IGeneradorToken>().Generar(cuenta, roles).Token;
        }

        /// <summary>
        /// Cliente HTTP autenticado con una cuenta de prueba de los roles indicados, sin Usuario vinculado.
        /// </summary>
        public static Task<HttpClient> ClienteConAsync(this IHost host, params string[] roles) => host.ClienteConAsync(null, roles);

        /// <summary>
        /// Cliente HTTP autenticado con una cuenta de prueba vinculada al Usuario indicado.
        /// </summary>
        public static async Task<HttpClient> ClienteConAsync(this IHost host, long? usuarioId, params string[] roles)
        {
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await host.TokenAsync(usuarioId, roles));
            return cliente;
        }
    }
}
