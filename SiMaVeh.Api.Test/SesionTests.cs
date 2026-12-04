using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model.Identidad;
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
    /// Vigencia de la sesion: el token lleva el security stamp de la cuenta y deja de valer en cuanto la cuenta cambia.
    /// </summary>
    public class SesionTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private sealed record Escenario(IHost Host, HttpClient Admin, HttpClient Ana, long IdAna, long UsuarioIdAna);

        private static async Task<HttpClient> LogueadoAsync(IHost host, string usuario, string password)
        {
            var respuesta = await host.GetTestClient().PostAsJsonAsync("/auth/login", new { usuario, password }, Ct);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var token = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement.GetProperty("token").GetString();

            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return cliente;
        }

        /// <summary>
        /// Admin logueado y una cuenta "ana" (rol Usuario) con sesion abierta.
        /// </summary>
        private static async Task<Escenario> EscenarioAsync()
        {
            var host = await HostDePrueba.CrearAsync();
            await host.InicializarIdentidadAsync();
            var admin = await LogueadoAsync(host, "admin", "admin");
            var alta = await admin.PostAsJsonAsync("/auth/cuentas", new
            {
                usuario = "ana",
                password = "clave1234",
                rol = Roles.Usuario,
                nuevoUsuario = new { nombre = "Ana", apellido = "Prueba", numeroDocumento = "123" }
            }, Ct);
            var cuenta = JsonDocument.Parse(await alta.Content.ReadAsStringAsync(Ct)).RootElement;
            var id = cuenta.GetProperty("id").GetInt64();
            var usuarioId = cuenta.GetProperty("usuarioId").GetInt64();
            var ana = await LogueadoAsync(host, "ana", "clave1234");
            Assert.Equal(HttpStatusCode.OK, (await ana.GetAsync("/auth/me", Ct)).StatusCode);

            return new Escenario(host, admin, ana, id, usuarioId);
        }

        private static async Task<HttpStatusCode> MeAsync(HttpClient cliente) => (await cliente.GetAsync("/auth/me", Ct)).StatusCode;

        [Fact]
        public async Task Bloquear_CortaLaSesionAlInstante()
        {
            var (host, admin, ana, id, usuarioId) = await EscenarioAsync();
            using var _ = host;

            await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { rol = Roles.Usuario, bloqueada = true, usuarioId }, Ct);

            Assert.Equal(HttpStatusCode.Unauthorized, await MeAsync(ana));
        }

        [Fact]
        public async Task CambiarRol_CortaLaSesion()
        {
            var (host, admin, ana, id, usuarioId) = await EscenarioAsync();
            using var _ = host;

            await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { rol = Roles.Administrador, bloqueada = false }, Ct);

            Assert.Equal(HttpStatusCode.Unauthorized, await MeAsync(ana));
        }

        [Fact]
        public async Task RestablecerPassword_CortaLaSesion()
        {
            var (host, admin, ana, id, usuarioId) = await EscenarioAsync();
            using var _ = host;

            await admin.PostAsJsonAsync($"/auth/cuentas/{id}/password", new { password = "otra12345" }, Ct);

            Assert.Equal(HttpStatusCode.Unauthorized, await MeAsync(ana));
        }

        [Fact]
        public async Task Borrar_CortaLaSesion()
        {
            var (host, admin, ana, id, usuarioId) = await EscenarioAsync();
            using var _ = host;

            await admin.DeleteAsync($"/auth/cuentas/{id}", Ct);

            Assert.Equal(HttpStatusCode.Unauthorized, await MeAsync(ana));
        }

        [Fact]
        public async Task CambiarSoloElEmail_NoCortaLaSesion()
        {
            var (host, admin, ana, id, usuarioId) = await EscenarioAsync();
            using var _ = host;

            var respuesta = await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { email = "ana@ejemplo.com", rol = Roles.Usuario, bloqueada = false, usuarioId }, Ct);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal(HttpStatusCode.OK, await MeAsync(ana));
        }

        [Fact]
        public async Task ModificarConDatosInvalidos_NoGuardaNada()
        {
            var (host, admin, ana, id, usuarioId) = await EscenarioAsync();
            using var _ = host;

            var respuesta = await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { email = "nuevo@ejemplo.com", rol = Roles.Administrador, bloqueada = true, usuarioId = 999 }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            using var scope = host.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
            var cuenta = await userManager.FindByIdAsync(id.ToString());
            Assert.Null(cuenta.Email);
            Assert.Null(cuenta.LockoutEnd);
            Assert.Equal([Roles.Usuario], await userManager.GetRolesAsync(cuenta));
            Assert.Equal(HttpStatusCode.OK, await MeAsync(ana));
        }

        [Fact]
        public async Task TokenSinSello_EsRechazado()
        {
            using var host = await HostDePrueba.CrearAsync();
            await host.InicializarIdentidadAsync();
            using var scope = host.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
            var admin = await userManager.FindByNameAsync("admin");
            //Simula un token emitido antes de que existiera el claim del sello.
            admin.SecurityStamp = null;
            var token = scope.ServiceProvider.GetRequiredService<SiMaVeh.Api.Seguridad.Interfaces.IGeneradorToken>().Generar(admin, [Roles.Administrador]).Token;
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            Assert.Equal(HttpStatusCode.Unauthorized, await MeAsync(cliente));
        }
    }
}
