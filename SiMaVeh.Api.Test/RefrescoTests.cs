using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Refresh token rotativo (decision del 2026-12-27): el token de acceso dura poco y la sesion se renueva con un token
    /// de refresco que se canjea una sola vez.
    /// </summary>
    public class RefrescoTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        /// <summary>
        /// Reloj que avanza a pedido. Arranca en la hora real: los tokens de acceso los valida IdentityModel con su reloj.
        /// </summary>
        private sealed class RelojDePrueba : TimeProvider
        {
            public DateTimeOffset Ahora { get; private set; } = DateTimeOffset.UtcNow;

            public override DateTimeOffset GetUtcNow() => Ahora;

            public void Avanzar(TimeSpan lapso) => Ahora += lapso;
        }

        private sealed record Sesion(string Token, DateTimeOffset ExpiraEn, string TokenRefresco, DateTimeOffset TokenRefrescoExpiraEn);

        private static async Task<(IHost Host, RelojDePrueba Reloj)> HostAsync()
        {
            var reloj = new RelojDePrueba();
            var host = await HostDePrueba.CrearAsync(servicios: s => s.AddSingleton<TimeProvider>(reloj));
            await host.InicializarIdentidadAsync();
            return (host, reloj);
        }

        private static async Task<Sesion> LeerAsync(HttpResponseMessage respuesta)
        {
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement;
            Assert.Equal("admin", json.GetProperty("cuenta").GetProperty("usuario").GetString());
            return new Sesion(
                json.GetProperty("token").GetString(),
                json.GetProperty("expiraEn").GetDateTimeOffset(),
                json.GetProperty("tokenRefresco").GetString(),
                json.GetProperty("tokenRefrescoExpiraEn").GetDateTimeOffset());
        }

        private static async Task<Sesion> LoginAsync(IHost host) =>
            await LeerAsync(await host.GetTestClient().PostAsJsonAsync("/auth/login", new { usuario = "admin", password = "admin" }, Ct));

        private static Task<HttpResponseMessage> RefrescarAsync(IHost host, string tokenRefresco) =>
            host.GetTestClient().PostAsJsonAsync("/auth/refrescar", new { tokenRefresco }, Ct);

        private static async Task<HttpStatusCode> MeAsync(IHost host, string token)
        {
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return (await cliente.GetAsync("/auth/me", Ct)).StatusCode;
        }

        private static async Task AssertVencidaAsync(HttpResponseMessage respuesta)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
            Assert.Equal([MensajesSeguridad.SesionVencida], JsonSerializer.Deserialize<string[]>(await respuesta.Content.ReadAsStringAsync(Ct)));
        }

        [Fact]
        public async Task Login_DevuelveUnTokenDeAccesoCortoYUnoDeRefrescoDeSieteDias()
        {
            var (host, reloj) = await HostAsync();
            using var _ = host;

            var sesion = await LoginAsync(host);

            Assert.Equal(reloj.Ahora.AddMinutes(30), sesion.ExpiraEn, TimeSpan.FromSeconds(1));
            Assert.Equal(reloj.Ahora.AddDays(7), sesion.TokenRefrescoExpiraEn, TimeSpan.FromSeconds(1));
            Assert.False(string.IsNullOrEmpty(sesion.TokenRefresco));
        }

        [Fact]
        public async Task Refrescar_DevuelveTokensNuevosQueSirven()
        {
            var (host, _) = await HostAsync();
            using var __ = host;
            var sesion = await LoginAsync(host);

            var nueva = await LeerAsync(await RefrescarAsync(host, sesion.TokenRefresco));

            Assert.NotEqual(sesion.TokenRefresco, nueva.TokenRefresco);
            Assert.Equal(HttpStatusCode.OK, await MeAsync(host, nueva.Token));
            //Rota: el nuevo tambien se canjea.
            await LeerAsync(await RefrescarAsync(host, nueva.TokenRefresco));
        }

        [Fact]
        public async Task CadaRefresco_RenuevaElPlazoCompleto()
        {
            var (host, reloj) = await HostAsync();
            using var _ = host;
            var sesion = await LoginAsync(host);

            reloj.Avanzar(TimeSpan.FromDays(6));
            var renovada = await LeerAsync(await RefrescarAsync(host, sesion.TokenRefresco));
            reloj.Avanzar(TimeSpan.FromDays(6));

            Assert.Equal(reloj.Ahora.AddDays(1), renovada.TokenRefrescoExpiraEn, TimeSpan.FromSeconds(1));
            await LeerAsync(await RefrescarAsync(host, renovada.TokenRefresco));
        }

        [Fact]
        public async Task TokenVencido_Responde401()
        {
            var (host, reloj) = await HostAsync();
            using var _ = host;
            var sesion = await LoginAsync(host);

            reloj.Avanzar(TimeSpan.FromDays(7) + TimeSpan.FromSeconds(1));

            await AssertVencidaAsync(await RefrescarAsync(host, sesion.TokenRefresco));
        }

        [Fact]
        public async Task ReusoDeUnTokenYaCanjeado_CortaLaSesion()
        {
            //Alguien mas tenia el token: el siguiente de la cadena tambien deja de valer.
            var (host, reloj) = await HostAsync();
            using var _ = host;
            var sesion = await LoginAsync(host);
            var nueva = await LeerAsync(await RefrescarAsync(host, sesion.TokenRefresco));

            reloj.Avanzar(ServicioRefresco.GraciaReuso + TimeSpan.FromSeconds(1));

            await AssertVencidaAsync(await RefrescarAsync(host, sesion.TokenRefresco));
            await AssertVencidaAsync(await RefrescarAsync(host, nueva.TokenRefresco));
        }

        [Fact]
        public async Task ReusoDentroDelMargenDeGracia_SeRechazaSinCortarLaSesion()
        {
            //Dos pestañas que refrescan a la vez: la segunda no gana, pero la primera sigue.
            var (host, reloj) = await HostAsync();
            using var _ = host;
            var sesion = await LoginAsync(host);
            var nueva = await LeerAsync(await RefrescarAsync(host, sesion.TokenRefresco));

            reloj.Avanzar(TimeSpan.FromSeconds(5));

            await AssertVencidaAsync(await RefrescarAsync(host, sesion.TokenRefresco));
            await LeerAsync(await RefrescarAsync(host, nueva.TokenRefresco));
        }

        [Fact]
        public async Task OtrasSesionesDeLaMismaCuenta_SiguenAlCortarUna()
        {
            var (host, reloj) = await HostAsync();
            using var _ = host;
            var robada = await LoginAsync(host);
            var otra = await LoginAsync(host);
            await RefrescarAsync(host, robada.TokenRefresco);
            reloj.Avanzar(ServicioRefresco.GraciaReuso + TimeSpan.FromSeconds(1));

            await AssertVencidaAsync(await RefrescarAsync(host, robada.TokenRefresco));

            await LeerAsync(await RefrescarAsync(host, otra.TokenRefresco));
        }

        [Fact]
        public async Task CerrarSesion_RevocaElTokenDeRefresco()
        {
            var (host, _) = await HostAsync();
            using var __ = host;
            var sesion = await LoginAsync(host);

            var cierre = await host.GetTestClient().PostAsJsonAsync("/auth/cerrar-sesion", new { tokenRefresco = sesion.TokenRefresco }, Ct);
            var desconocido = await host.GetTestClient().PostAsJsonAsync("/auth/cerrar-sesion", new { tokenRefresco = "no-existe" }, Ct);

            Assert.Equal(HttpStatusCode.NoContent, cierre.StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, desconocido.StatusCode);
            await AssertVencidaAsync(await RefrescarAsync(host, sesion.TokenRefresco));
        }

        [Fact]
        public async Task CambiarPassword_InvalidaLosTokensDeRefrescoAnterioresYDevuelveUnoNuevo()
        {
            var (host, _) = await HostAsync();
            using var __ = host;
            var sesion = await LoginAsync(host);
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);

            var cambio = await LeerAsync(await cliente.PostAsJsonAsync("/auth/cambiar-password", new { passwordActual = "admin", passwordNueva = "nueva1234" }, Ct));

            await AssertVencidaAsync(await RefrescarAsync(host, sesion.TokenRefresco));
            await LeerAsync(await RefrescarAsync(host, cambio.TokenRefresco));
        }

        [Fact]
        public async Task CuentaBloqueadaOConOtroSello_NoRefresca()
        {
            //Bloquear, cambiar el rol o restablecer la contrasena cambian el security stamp, como al cortar el token de acceso.
            var (host, _) = await HostAsync();
            using var __ = host;
            var sesion = await LoginAsync(host);
            using (var scope = host.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
                await userManager.UpdateSecurityStampAsync(await userManager.FindByNameAsync("admin"));
            }

            await AssertVencidaAsync(await RefrescarAsync(host, sesion.TokenRefresco));
        }

        [Theory]
        [InlineData("{}")]
        [InlineData("{\"tokenRefresco\":\" \"}")]
        public async Task SinToken_Responde400(string cuerpo)
        {
            var (host, _) = await HostAsync();
            using var __ = host;

            var respuesta = await host.GetTestClient().PostAsync("/auth/refrescar", new StringContent(cuerpo, System.Text.Encoding.UTF8, "application/json"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([MensajesSeguridad.FaltaTokenRefresco], JsonSerializer.Deserialize<string[]>(await respuesta.Content.ReadAsStringAsync(Ct)));
        }

        [Fact]
        public async Task SeGuardaSoloElHashDelToken()
        {
            var (host, _) = await HostAsync();
            using var __ = host;
            var sesion = await LoginAsync(host);

            using var scope = host.Services.CreateScope();
            var guardada = Assert.Single(scope.ServiceProvider.GetRequiredService<SiMaVehIdentidadContext>().SesionesRefresco.ToList());
            Assert.NotEqual(sesion.TokenRefresco, guardada.HashToken);
            Assert.Equal(SesionRefresco.LargoHash, guardada.HashToken.Length);
        }

        [Theory]
        [InlineData(nameof(OpcionesJwt.DiasRefresco), "0")]
        [InlineData(nameof(OpcionesJwt.MinutosExpiracion), "-1")]
        public async Task PlazosInvalidos_LaApiNoArranca(string opcion, string valor)
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string> { [$"{OpcionesJwt.Seccion}:{opcion}"] = valor }));

            Assert.Contains(error.Failures, f => f.Contains($"'{OpcionesJwt.Seccion}:{opcion}' debe ser mayor que cero."));
        }
    }
}
