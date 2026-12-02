using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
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

        public static async Task<IHost> CrearAsync()
        {
            var edmModel = new SiMaVehODataModelBuilder(new EntityTypeGetter()).GetEdmModel();
            var baseIdentidad = $"identidad-{Guid.NewGuid()}";

            return await new HostBuilder()
                .ConfigureAppConfiguration(c => c.AddInMemoryCollection(new Dictionary<string, string>
                {
                    [$"{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}"] = ClaveJwt
                }))
                .ConfigureWebHost(web => web
                    .UseTestServer()
                    .ConfigureServices((contexto, services) =>
                    {
                        services.AddSingleton<IEdmModel>(edmModel);
                        services.AddSingleton<IInformacionVersion, InformacionVersion>();
                        services.AddSingleton<IGeneradorContratoOpenApi, GeneradorContratoOpenApi>();
                        services.AddSingleton<IRepository<Usuario, long>, UsuariosDePrueba>();
                        services.AddDbContext<SiMaVehIdentidadContext>(o => o.UseInMemoryDatabase(baseIdentidad));
                        services.AgregarSeguridad(contexto.Configuration, contexto.HostingEnvironment);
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
        /// Ejecuta la inicializacion de Identity (roles y administrador inicial), como Startup.
        /// </summary>
        public static async Task InicializarIdentidadAsync(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<InicializadorIdentidad>().InicializarAsync();
        }

        /// <summary>
        /// Token valido para una cuenta ficticia con los roles indicados (sin pasar por el login).
        /// </summary>
        public static string Token(this IHost host, params string[] roles)
        {
            using var scope = host.Services.CreateScope();
            var cuenta = new Cuenta { Id = 999, UserName = "prueba" };

            return scope.ServiceProvider.GetRequiredService<IGeneradorToken>().Generar(cuenta, roles).Token;
        }

        /// <summary>
        /// Cliente HTTP autenticado con un token de los roles indicados.
        /// </summary>
        public static HttpClient ClienteCon(this IHost host, params string[] roles)
        {
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", host.Token(roles));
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
