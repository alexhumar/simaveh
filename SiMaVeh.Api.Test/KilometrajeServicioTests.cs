using Microsoft.EntityFrameworkCore;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Domain.Models;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// De punta a punta por HTTP: el servicio reparador lleva su kilometraje al vehiculo (solo sube), y el del vehiculo se
    /// puede corregir a mano.
    /// </summary>
    /// <remarks>
    /// Escenario: Ana (Usuario) con un automovil de 1.000 km.
    /// </remarks>
    public class KilometrajeServicioTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        private static StringContent Servicio(decimal kilometraje) => Json(
            $"{{\"FechaInicio\":\"2026-01-10T09:00:00-03:00\",\"FechaFin\":\"2026-01-10T18:00:00-03:00\",\"KilometrajeVehiculo\":{kilometraje},\"MontoManoObra\":0}}");

        private static async Task<(HttpClient Ana, long AutoId)> EscenarioAsync()
        {
            var host = await HostDePrueba.CrearAsync();
            var usuarioId = await host.CrearUsuarioAsync("Ana");
            var autoId = await host.EnDominioAsync(async ctx =>
            {
                var auto = new Automovil { Patente = "AAA111", NumeroChasis = "C1", AnioFabricacion = 2020, Kilometraje = 1000 };
                auto.Cambiar(await ctx.Usuarios.SingleAsync(u => u.Id == usuarioId, Ct));
                ctx.Add(auto);
                await ctx.SaveChangesAsync(Ct);
                return auto.Id;
            });

            return (await host.ClienteConAsync(usuarioId, Roles.Usuario), autoId);
        }

        private static async Task<decimal> KilometrajeAsync(HttpClient cliente, long autoId) =>
            JsonDocument.Parse(await cliente.GetStringAsync(Url($"Automoviles({autoId})"), Ct)).RootElement.GetProperty("Kilometraje").GetDecimal();

        private static async Task<long> CrearServicioAsync(HttpClient cliente, long autoId, decimal kilometraje)
        {
            var respuesta = await cliente.PostAsync(Url($"Automoviles({autoId})/ServiciosReparadores"), Servicio(kilometraje), Ct);
            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            return JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement.GetProperty("Id").GetInt64();
        }

        [Fact]
        public async Task AltaDesdeElAutomovil_ConMasKilometros_SubeElDelVehiculo()
        {
            var (ana, autoId) = await EscenarioAsync();

            await CrearServicioAsync(ana, autoId, 5000);

            Assert.Equal(5000, await KilometrajeAsync(ana, autoId));
        }

        [Fact]
        public async Task AltaDeUnServicioViejo_NoBajaElDelVehiculo()
        {
            var (ana, autoId) = await EscenarioAsync();

            await CrearServicioAsync(ana, autoId, 400);

            Assert.Equal(1000, await KilometrajeAsync(ana, autoId));
        }

        [Fact]
        public async Task PatchDelKilometrajeDelServicio_SubeElDelVehiculo()
        {
            var (ana, autoId) = await EscenarioAsync();
            var servicioId = await CrearServicioAsync(ana, autoId, 800);

            var respuesta = await ana.PatchAsync(Url($"ServiciosReparadores({servicioId})"), Json("{\"KilometrajeVehiculo\":7000}"), Ct);

            Assert.True(respuesta.IsSuccessStatusCode);
            Assert.Equal(7000, await KilometrajeAsync(ana, autoId));
        }

        [Fact]
        public async Task KilometrajeDelVehiculo_SePuedeCorregirAMano()
        {
            var (ana, autoId) = await EscenarioAsync();
            await CrearServicioAsync(ana, autoId, 5000);

            var respuesta = await ana.PatchAsync(Url($"Automoviles({autoId})"), Json("{\"Kilometraje\":4500}"), Ct);

            Assert.True(respuesta.IsSuccessStatusCode);
            Assert.Equal(4500, await KilometrajeAsync(ana, autoId));
        }
    }
}
