using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Test.Helpers;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Limite de intentos de inicio de sesion por IP (<see cref="PoliticaLimiteLogin"/>).
    /// </summary>
    public class LimiteLoginTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static Task<IHost> HostConLimiteAsync(int intentos) =>
            HostDePrueba.CrearAsync(new Dictionary<string, string>
            {
                [$"{OpcionesLimiteLogin.Seccion}:{nameof(OpcionesLimiteLogin.Intentos)}"] = intentos.ToString()
            });

        private static Task<HttpResponseMessage> LoginAsync(HttpClient cliente, string password) =>
            cliente.PostAsJsonAsync("/auth/login", new { usuario = "admin", password }, Ct);

        [Fact]
        public async Task DentroDelLimite_ElLoginFunciona()
        {
            using var host = await HostConLimiteAsync(3);
            await host.InicializarIdentidadAsync();
            var cliente = host.GetTestClient();

            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(cliente, "incorrecta")).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(cliente, "incorrecta")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await LoginAsync(cliente, "admin")).StatusCode);
        }

        [Fact]
        public async Task SuperadoElLimite_Responde429ConMensajeYRetryAfter()
        {
            using var host = await HostConLimiteAsync(3);
            await host.InicializarIdentidadAsync();
            var cliente = host.GetTestClient();
            for (var i = 0; i < 3; i++)
            {
                await LoginAsync(cliente, "incorrecta");
            }

            //Ni siquiera con la contrasena correcta: el limite corta antes de verificarla.
            var respuesta = await LoginAsync(cliente, "admin");

            Assert.Equal(HttpStatusCode.TooManyRequests, respuesta.StatusCode);
            Assert.NotNull(respuesta.Headers.RetryAfter);
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct));
            Assert.Equal([MensajesSeguridad.DemasiadosIntentos], json.RootElement.Deserialize<string[]>());
        }

        [Fact]
        public async Task ElLimiteSoloAplicaAlLogin()
        {
            using var host = await HostConLimiteAsync(1);
            var cliente = host.GetTestClient();

            for (var i = 0; i < 3; i++)
            {
                Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/version", Ct)).StatusCode);
            }
        }

        [Theory]
        [InlineData(nameof(OpcionesLimiteLogin.Intentos))]
        [InlineData(nameof(OpcionesLimiteLogin.VentanaSegundos))]
        public async Task OpcionesInvalidas_LaApiNoArranca(string opcion)
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string> { [$"{OpcionesLimiteLogin.Seccion}:{opcion}"] = "0" }));

            Assert.Contains(error.Failures, f => f.Contains($"'{OpcionesLimiteLogin.Seccion}:{opcion}' debe ser mayor que cero."));
        }
    }
}
