using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato;
using SiMaVeh.Api.Contrato.Interfaces;
using SiMaVeh.Api.Extensions;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.BusinessLogic.Entities;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test.Helpers
{
    /// <summary>
    /// Host en memoria con la misma configuracion de MVC/OData y de seguridad que Startup, sin base de datos de dominio.
    /// Las cuentas (Identity) usan EF InMemory.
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
        public static async Task<IHost> CrearAsync(IDictionary<string, string> configuracion = null, string entorno = null)
        {
            var edmModel = new SiMaVehODataModelBuilder(new EntityTypeGetter()).GetEdmModel();
            var baseIdentidad = $"identidad-{Guid.NewGuid()}";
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
                .ConfigureAppConfiguration(c => c.AddInMemoryCollection(valores))
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices((contexto, services) =>
                    {
                        services.AddSingleton<IEdmModel>(edmModel);
                        services.AddSingleton<IInformacionVersion, InformacionVersion>();
                        services.AddSingleton<IGeneradorContratoOpenApi, GeneradorContratoOpenApi>();
                        services.AddSingleton<IDescriptorSeguridadContrato, DescriptorSeguridadContrato>();
                        services.AddSingleton<IDescriptorContratoAutenticacion, DescriptorContratoAutenticacion>();
                        services.AddSingleton<IRepository<Usuario, long>, UsuariosDePrueba>();
                        //InMemory no tiene transacciones: se ignoran (ServicioCuentas usa una al modificar cuentas).
                        services.AddDbContext<SiMaVehIdentidadContext>(o => o
                            .UseInMemoryDatabase(baseIdentidad)
                            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
                        services.AgregarSeguridad(contexto.Configuration);
                        services.AddControllers(o =>
                            {
                                o.EnableEndpointRouting = false;
                                o.AgregarFiltrosSeguridad();
                            })
                            .AddApplicationPart(typeof(Startup).Assembly)
                            //El MetadataController de OData vive en su propio ensamblado y hay que registrarlo para que $metadata responda.
                            .AddApplicationPart(typeof(Microsoft.AspNetCore.OData.Routing.Controllers.MetadataController).Assembly)
                            .AddOData(o => o.AddRouteComponents(UriConstants.PrefijoRutaOData, edmModel));
                    })
                    .Configure(app =>
                    {
                        app.ConfigurarSwaggerUI();
                        app.UseRouting();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(e => e.MapControllers());
                    }))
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
        /// Crea una cuenta real con los roles indicados (sin contrasena) y devuelve un token para ella, sin pasar por el
        /// login. Tiene que ser una cuenta existente: la API rechaza tokens de cuentas inexistentes o con otro security stamp.
        /// </summary>
        public static async Task<string> TokenAsync(this IHost host, params string[] roles)
        {
            await host.InicializarIdentidadAsync();
            using var scope = host.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
            var cuenta = new Cuenta { UserName = $"prueba-{Guid.NewGuid():N}" };
            await userManager.CreateAsync(cuenta);
            foreach (var rol in roles)
            {
                await userManager.AddToRoleAsync(cuenta, rol);
            }

            return scope.ServiceProvider.GetRequiredService<IGeneradorToken>().Generar(cuenta, roles).Token;
        }

        /// <summary>
        /// Cliente HTTP autenticado con una cuenta de prueba de los roles indicados.
        /// </summary>
        public static async Task<HttpClient> ClienteConAsync(this IHost host, params string[] roles)
        {
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await host.TokenAsync(roles));
            return cliente;
        }

        /// <summary>
        /// Repositorio de Usuarios del dominio para los tests de cuentas (sin base de datos).
        /// </summary>
        public class UsuariosDePrueba : IRepository<Usuario, long>
        {
            private readonly Dictionary<long, Usuario> usuarios = [];

            public void Agregar(long id) => usuarios[id] = new Usuario { Id = id };

            public Task<int> AddAsync(Usuario element) { usuarios[element.Id] = element; return Task.FromResult(1); }

            public IQueryable<Usuario> GetQueryable() => usuarios.Values.AsQueryable();

            public Task<Usuario> FindAsync(long key) => Task.FromResult(usuarios.GetValueOrDefault(key));

            public Task<int> RemoveAsync(Usuario element) => Task.FromResult(usuarios.Remove(element.Id) ? 1 : 0);

            public Task<int> UpdateAsync(Usuario element) => Task.FromResult(1);

            public Task<int> SaveChangesAsync() => Task.FromResult(0);
        }
    }
}
