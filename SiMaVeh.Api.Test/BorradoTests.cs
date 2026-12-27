using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Borrar algo referenciado por otras entidades se rechaza con 409 y el mensaje dice que lo bloquea
    /// (<see cref="Model.VerificadorBorrado"/>). Los vinculos N:M se quitan solos.
    /// </summary>
    public class BorradoTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static string Mensaje(string relaciones) => string.Format(MensajesApi.BorradoConRelaciones, relaciones);

        private static async Task<string[]> MensajesAsync(HttpResponseMessage respuesta) =>
            JsonSerializer.Deserialize<string[]>(await respuesta.Content.ReadAsStringAsync(Ct));

        private static async Task<T> CrearAsync<T>(IHost host, Func<SiMaVehContext, T> crear) where T : class
        {
            return await host.EnDominioAsync(async ctx =>
            {
                var entidad = crear(ctx);
                await ctx.SaveChangesAsync(Ct);
                return entidad;
            });
        }

        [Fact]
        public async Task MarcaConUnGrupo_Responde409ConElMotivoYNoSeBorra()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var marca = await CrearAsync(host, ctx =>
            {
                var nueva = new Marca { Nombre = "Marca" };
                ctx.Add(new GrupoModelo { Nombre = "Grupo" }.Cambiar(nueva));
                return nueva;
            });

            var respuesta = await admin.DeleteAsync(Url($"Marcas({marca.Id})"), Ct);

            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);
            Assert.Equal([Mensaje("grupos de modelo")], await MensajesAsync(respuesta));
            Assert.True(await host.EnDominioAsync(ctx => ctx.Marcas.AnyAsync(m => m.Id == marca.Id, Ct)));
            Assert.Equal(marca.Id, await host.EnDominioAsync(ctx => ctx.GruposModelo.Select(g => g.Marca.Id).SingleAsync(Ct)));
        }

        [Fact]
        public async Task VariasRelaciones_SeNombranEnOrdenSinRepetir()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var marca = await CrearAsync(host, ctx =>
            {
                var nueva = new Marca { Nombre = "Marca" };
                ctx.AddRange(
                    new Neumatico { Modelo = "N1", IndiceVelocidad = "H" }.Cambiar(nueva),
                    new GrupoModelo { Nombre = "G1" }.Cambiar(nueva),
                    new GrupoModelo { Nombre = "G2" }.Cambiar(nueva));
                return nueva;
            });

            var respuesta = await admin.DeleteAsync(Url($"Marcas({marca.Id})"), Ct);

            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Equal([Mensaje("grupos de modelo, neumáticos")], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task AutomovilConUnServicio_Responde409()
        {
            //La clave foranea del servicio apunta a Vehiculo, el tipo base del Automovil.
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var auto = await CrearAsync(host, ctx =>
            {
                var nuevo = new Automovil { Patente = "AAA111", NumeroChasis = "CH1", AnioFabricacion = 2020 };
                ctx.Add(new ServicioReparador { FechaInicio = DateTime.Today, FechaFin = DateTime.Today, KilometrajeVehiculo = 1000 }.Cambiar(nuevo));
                return nuevo;
            });

            var respuesta = await admin.DeleteAsync(Url($"Automoviles({auto.Id})"), Ct);

            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Equal([Mensaje("servicios de reparadores")], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task ElUsuarioNoBorraSuAutomovilConServicios()
        {
            using var host = await HostDePrueba.CrearAsync();
            var idUsuario = await host.CrearUsuarioAsync("Ana");
            using var ana = await host.ClienteConAsync(idUsuario, Roles.Usuario);
            var auto = await host.EnDominioAsync(async ctx =>
            {
                var usuario = await ctx.Usuarios.SingleAsync(u => u.Id == idUsuario, Ct);
                var nuevo = new Automovil { Patente = "AAA111", NumeroChasis = "CH1", AnioFabricacion = 2020 };
                nuevo.Cambiar(usuario);
                ctx.Add(new ServicioReparador { FechaInicio = DateTime.Today, FechaFin = DateTime.Today, KilometrajeVehiculo = 1000 }.Cambiar(nuevo));
                await ctx.SaveChangesAsync(Ct);
                return nuevo;
            });

            var respuesta = await ana.DeleteAsync(Url($"Automoviles({auto.Id})"), Ct);

            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Equal([Mensaje("servicios de reparadores")], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task UsuarioVinculadoAUnaCuenta_Responde409()
        {
            using var host = await HostDePrueba.CrearAsync();
            var idUsuario = await host.CrearUsuarioAsync("Ana");
            using var _ = await host.ClienteConAsync(idUsuario, Roles.Usuario);
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var respuesta = await admin.DeleteAsync(Url($"Usuarios({idUsuario})"), Ct);

            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Equal([Mensaje("cuentas")], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task MarcaConCategorias_SeBorraYSeQuitanLosVinculos()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var marca = await CrearAsync(host, ctx =>
            {
                var nueva = new Marca { Nombre = "Marca" };
                nueva.Agregar(new CategoriaMarca { Nombre = "Categoria" });
                ctx.Add(nueva);
                return nueva;
            });

            var respuesta = await admin.DeleteAsync(Url($"Marcas({marca.Id})"), Ct);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
            Assert.False(await host.EnDominioAsync(ctx => ctx.Marcas.AnyAsync(m => m.Id == marca.Id, Ct)));
            Assert.Empty(await host.EnDominioAsync(ctx => ctx.CategoriasMarca.SelectMany(c => c.Marcas).ToListAsync(Ct)));
        }

        [Fact]
        public async Task SinRelaciones_SeBorra()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var marca = await CrearAsync(host, ctx => ctx.Add(new Marca { Nombre = "Marca" }).Entity);

            Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync(Url($"Marcas({marca.Id})"), Ct)).StatusCode);
        }

        [Fact]
        public async Task TodaEntidadQuePuedeImpedirUnBorrado_TieneNombre()
        {
            //Las que tienen una clave foranea restringida hacia otra entidad aparecen en el mensaje del 409.
            using var host = await HostDePrueba.CrearAsync();
            var dependientes = await host.EnDominioAsync(ctx => Task.FromResult(ctx.Model.GetEntityTypes()
                .SelectMany(e => e.GetDeclaredForeignKeys())
                .Where(fk => fk.DeleteBehavior != DeleteBehavior.Cascade)
                .Select(fk => fk.DeclaringEntityType.ClrType)
                .Distinct()
                .ToList()));

            Assert.NotEmpty(dependientes);
            Assert.All(dependientes, t => Assert.True(NombresEntidades.Plural(t) != null, $"Falta el nombre de {t.Name} en NombresEntidades"));
        }
    }
}
