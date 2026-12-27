using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.Domain.Constants;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Validators;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Reglas del dominio que dependen de una relacion (decisiones del 2026-12-26): se controlan tambien al asignarla por
    /// $ref, que valida la entidad resultante como el PATCH. Ademas, periodicidades sin repetir y catalogos calculados de
    /// solo lectura.
    /// </summary>
    public class ReglasDominioTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        private static StringContent Ref(string ruta) => Json($"{{\"@odata.id\":\"http://localhost{Url(ruta)}\"}}");

        private static Task<HttpResponseMessage> PatchAsync(HttpClient cliente, string ruta, string json) =>
            cliente.SendAsync(new HttpRequestMessage(HttpMethod.Patch, Url(ruta)) { Content = Json(json) }, Ct);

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

        #region Validacion al asignar por $ref

        [Fact]
        public async Task TipoCambio_MonedaDestinoIgualALaDeOrigen_Responde400YNoLaAsigna()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var tipoCambio = await CrearAsync(host, ctx =>
            {
                var ars = ctx.Add(new Moneda { Id = "ARS", Nombre = "Peso" }).Entity;
                ctx.Add(new Moneda { Id = "USD", Nombre = "Dolar" });
                return ctx.Add(new TipoCambio { CoeficienteCambio = 1000, Fecha = new DateTime(2026, 1, 1) }.CambiarMonedaOrigen(ars)).Entity;
            });

            var igual = await admin.PutAsync(Url($"TiposCambio({tipoCambio.Id})/MonedaDestino/$ref"), Ref("Monedas('ARS')"), Ct);
            var distinta = await admin.PutAsync(Url($"TiposCambio({tipoCambio.Id})/MonedaDestino/$ref"), Ref("Monedas('USD')"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, igual.StatusCode);
            Assert.Equal([ValidadorTipoCambio.MensajeMonedasIguales], await MensajesAsync(igual));
            Assert.Equal(HttpStatusCode.NoContent, distinta.StatusCode);
            Assert.Equal("USD", await host.EnDominioAsync(ctx => ctx.TiposCambio.Where(t => t.Id == tipoCambio.Id).Select(t => t.MonedaDestino.Id).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Persona_AsignarDniConUnNumeroQueNoLoEs_Responde400YNoLoAsigna()
        {
            //El formato del DNI depende del tipo: antes de esta regla, asignar el tipo por $ref no lo controlaba.
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var dni = await CrearAsync(host, ctx => ctx.Add(new TipoDocumento { Nombre = "DNI" }).Entity);
            var usuario = await CrearAsync(host, ctx => ctx.Add(new Usuario { Nombre = "Ana", Apellido = "Gomez", NumeroDocumento = "AB123456" }).Entity);

            var respuesta = await admin.PutAsync(Url($"Usuarios({usuario.Id})/TipoDocumento/$ref"), Ref($"TiposDocumento({dni.Id})"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([ValidadorPersona.MensajeDni], await MensajesAsync(respuesta));
            Assert.Null(await host.EnDominioAsync(ctx => ctx.Usuarios.Where(u => u.Id == usuario.Id).Select(u => u.TipoDocumento).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Periodicidad_PorDefectoConModelo_Responde400()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var modelo = await CrearAsync(host, ctx => ctx.Add(new ModeloVehiculo { Version = "1.6" }).Entity);
            var periodicidad = await CrearAsync(host, ctx => ctx.Add(new PeriodicidadMantenimiento { Kilometros = 10000, EsDefault = true }).Entity);

            var respuesta = await admin.PutAsync(Url($"PeriodicidadesMantenimiento({periodicidad.Id})/ModeloVehiculo/$ref"), Ref($"ModelosVehiculo({modelo.Id})"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([ValidadorPeriodicidadMantenimiento.MensajeDefaultConModelo], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task Periodicidad_PatchAPorDefectoConModelo_Responde400()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var periodicidad = await CrearAsync(host, ctx =>
                ctx.Add(new PeriodicidadMantenimiento { Kilometros = 10000 }.Cambiar(new ModeloVehiculo { Version = "1.6" })).Entity);

            var respuesta = await PatchAsync(admin, $"PeriodicidadesMantenimiento({periodicidad.Id})", "{\"EsDefault\":true}");

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([ValidadorPeriodicidadMantenimiento.MensajeDefaultConModelo], await MensajesAsync(respuesta));
        }

        #endregion

        #region Periodicidades sin repetir

        [Fact]
        public async Task Periodicidad_DosPorDefectoDelMismoRepuesto_Responde400_DeOtroRepuestoNo()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (repuesto, otro) = await host.EnDominioAsync(async ctx =>
            {
                var r = ctx.Add(new Repuesto { CodigoIdentificador = "REP-1" }).Entity;
                var o = ctx.Add(new Repuesto { CodigoIdentificador = "REP-2" }).Entity;
                ctx.Add(new PeriodicidadMantenimiento { Kilometros = 10000, EsDefault = true }.Cambiar(r));
                await ctx.SaveChangesAsync(Ct);
                return (r, o);
            });
            var nueva = await CrearAsync(host, ctx => ctx.Add(new PeriodicidadMantenimiento { Kilometros = 20000, EsDefault = true }).Entity);

            var repetida = await admin.PutAsync(Url($"PeriodicidadesMantenimiento({nueva.Id})/Repuesto/$ref"), Ref($"Repuestos({repuesto.Id})"), Ct);
            var deOtro = await admin.PutAsync(Url($"PeriodicidadesMantenimiento({nueva.Id})/Repuesto/$ref"), Ref($"Repuestos({otro.Id})"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, repetida.StatusCode);
            Assert.Equal(["Ya existe una periodicidad por defecto de ese repuesto."], await MensajesAsync(repetida));
            Assert.Equal(HttpStatusCode.NoContent, deOtro.StatusCode);
        }

        [Fact]
        public async Task Periodicidad_PatchAPorDefectoConOtraPorDefecto_Responde400()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var periodicidad = await host.EnDominioAsync(async ctx =>
            {
                var r = ctx.Add(new Repuesto { CodigoIdentificador = "REP-1" }).Entity;
                ctx.Add(new PeriodicidadMantenimiento { Kilometros = 10000, EsDefault = true }.Cambiar(r));
                var p = ctx.Add(new PeriodicidadMantenimiento { Kilometros = 20000 }.Cambiar(r)).Entity;
                await ctx.SaveChangesAsync(Ct);
                return p;
            });

            var respuesta = await PatchAsync(admin, $"PeriodicidadesMantenimiento({periodicidad.Id})", "{\"EsDefault\":true}");

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(["Ya existe una periodicidad por defecto de ese repuesto."], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task Periodicidad_DosDelMismoRepuestoYModelo_Responde400_ConOtroModeloNo()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (modelo, otroModelo, nueva) = await host.EnDominioAsync(async ctx =>
            {
                var r = ctx.Add(new Repuesto { CodigoIdentificador = "REP-1" }).Entity;
                var m = ctx.Add(new ModeloVehiculo { Version = "1.6" }).Entity;
                var o = ctx.Add(new ModeloVehiculo { Version = "2.0" }).Entity;
                ctx.Add(new PeriodicidadMantenimiento { Kilometros = 10000 }.Cambiar(r).Cambiar(m));
                var n = ctx.Add(new PeriodicidadMantenimiento { Kilometros = 15000 }.Cambiar(r)).Entity;
                await ctx.SaveChangesAsync(Ct);
                return (m, o, n);
            });

            var repetida = await admin.PutAsync(Url($"PeriodicidadesMantenimiento({nueva.Id})/ModeloVehiculo/$ref"), Ref($"ModelosVehiculo({modelo.Id})"), Ct);
            var conOtro = await admin.PutAsync(Url($"PeriodicidadesMantenimiento({nueva.Id})/ModeloVehiculo/$ref"), Ref($"ModelosVehiculo({otroModelo.Id})"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, repetida.StatusCode);
            Assert.Equal(["Ya existe una periodicidad de ese repuesto para ese modelo."], await MensajesAsync(repetida));
            Assert.Equal(HttpStatusCode.NoContent, conOtro.StatusCode);
        }

        #endregion

        #region Catalogos calculados de solo lectura

        [Theory]
        [InlineData(EntitySet.EquipamientoAirbag)]
        [InlineData(EntitySet.UbicacionPieza)]
        public async Task CatalogoCalculado_NiElAdministradorLoEscribe(string conjunto)
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var lectura = await admin.GetAsync(Url(conjunto), Ct);
            var alta = await admin.PostAsync(Url(conjunto), Json("{}"), Ct);
            var edicion = await PatchAsync(admin, $"{conjunto}('X')", "{}");
            var reemplazo = await admin.PutAsync(Url($"{conjunto}('X')"), Json("{}"), Ct);
            var baja = await admin.DeleteAsync(Url($"{conjunto}('X')"), Ct);

            Assert.Equal(HttpStatusCode.OK, lectura.StatusCode);
            Assert.All([alta, edicion, reemplazo, baja], r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        }

        #endregion
    }
}
