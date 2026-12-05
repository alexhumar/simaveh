using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    public class CuentasTests
    {
        private static System.Threading.CancellationToken Ct => TestContext.Current.CancellationToken;

        private static async Task<IHost> HostInicializadoAsync()
        {
            var host = await HostDePrueba.CrearAsync();
            await host.InicializarIdentidadAsync();
            return host;
        }

        private static Task<HttpResponseMessage> LoginAsync(HttpClient cliente, string usuario, string password) =>
            cliente.PostAsJsonAsync("/auth/login", new { usuario, password }, Ct);

        private static async Task<HttpClient> ClienteLogueadoAsync(IHost host, string usuario, string password)
        {
            var respuesta = await LoginAsync(host.GetTestClient(), usuario, password);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var token = (await Json(respuesta)).GetProperty("token").GetString();

            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return cliente;
        }

        private static async Task<JsonElement> Json(HttpResponseMessage respuesta) =>
            JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement;

        /// <summary>
        /// Crea una cuenta. Con rol Usuario y sin usuarioId, crea tambien su Usuario del dominio (el vinculo es obligatorio).
        /// </summary>
        private static async Task<long> CrearCuentaAsync(HttpClient admin, string usuario, string rol, long? usuarioId = null)
        {
            object cuerpo = rol == Roles.Usuario && usuarioId == null
                ? new { usuario, password = "clave1234", rol, nuevoUsuario = new { nombre = usuario, apellido = "Prueba", numeroDocumento = $"{usuario}-doc" } }
                : new { usuario, password = "clave1234", rol, usuarioId };
            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", cuerpo, Ct);
            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            return (await Json(respuesta)).GetProperty("id").GetInt64();
        }

        private static async Task<long?> UsuarioIdDeAsync(HttpClient admin, long cuentaId)
        {
            var usuarioId = (await Json(await admin.GetAsync($"/auth/cuentas/{cuentaId}", Ct))).GetProperty("usuarioId");
            return usuarioId.ValueKind == JsonValueKind.Null ? null : usuarioId.GetInt64();
        }

        #region Administrador inicial

        [Fact]
        public async Task Inicializacion_CreaRolesYAdminConPasswordAdmin()
        {
            using var host = await HostInicializadoAsync();

            var respuesta = await LoginAsync(host.GetTestClient(), "admin", "admin");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuenta = (await Json(respuesta)).GetProperty("cuenta");
            Assert.Equal("admin", cuenta.GetProperty("usuario").GetString());
            Assert.Equal([Roles.Administrador], cuenta.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
            Assert.True(cuenta.GetProperty("debeCambiarPassword").GetBoolean());
        }

        [Fact]
        public async Task Inicializacion_EsIdempotente()
        {
            using var host = await HostInicializadoAsync();
            await host.InicializarIdentidadAsync();

            using var scope = host.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
            Assert.Single(userManager.Users);
            Assert.Single(await userManager.GetUsersInRoleAsync(Roles.Administrador));
        }

        [Fact]
        public async Task Inicializacion_NoRecreaElAdminSiYaHayOtroAdministrador()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            await CrearCuentaAsync(admin, "otroadmin", Roles.Administrador);
            using (var scope = host.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Cuenta>>();
                await userManager.DeleteAsync(await userManager.FindByNameAsync("admin"));
            }

            await host.InicializarIdentidadAsync();

            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(host.GetTestClient(), "admin", "admin")).StatusCode);
        }

        #endregion

        #region Login y sesion

        [Theory]
        [InlineData("admin", "incorrecta")]
        [InlineData("noexiste", "admin")]
        public async Task Login_CredencialesInvalidas_401ConMensajeGenerico(string usuario, string password)
        {
            using var host = await HostInicializadoAsync();

            var respuesta = await LoginAsync(host.GetTestClient(), usuario, password);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
            Assert.Equal(["Usuario o contraseña incorrectos."], (await Json(respuesta)).EnumerateArray().Select(m => m.GetString()));
        }

        [Fact]
        public async Task Login_SinDatos_400()
        {
            using var host = await HostInicializadoAsync();

            var respuesta = await LoginAsync(host.GetTestClient(), "", "");

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task Login_BloqueaLaCuentaTrasCincoIntentosFallidos()
        {
            using var host = await HostInicializadoAsync();
            for (var i = 0; i < 5; i++)
            {
                await LoginAsync(host.GetTestClient(), "admin", "incorrecta");
            }

            var respuesta = await LoginAsync(host.GetTestClient(), "admin", "admin");

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }

        [Fact]
        public async Task Me_DevuelveLaCuentaDelToken()
        {
            using var host = await HostInicializadoAsync();
            var cliente = await ClienteLogueadoAsync(host, "admin", "admin");

            var respuesta = await cliente.GetAsync("/auth/me", Ct);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal("admin", (await Json(respuesta)).GetProperty("usuario").GetString());
        }

        [Fact]
        public async Task Me_SinToken_401()
        {
            using var host = await HostInicializadoAsync();

            Assert.Equal(HttpStatusCode.Unauthorized, (await host.GetTestClient().GetAsync("/auth/me", Ct)).StatusCode);
        }

        [Fact]
        public async Task CambiarPassword_ValidaLaPoliticaYQuitaLaMarca()
        {
            using var host = await HostInicializadoAsync();
            var cliente = await ClienteLogueadoAsync(host, "admin", "admin");

            var debil = await cliente.PostAsJsonAsync("/auth/cambiar-password", new { passwordActual = "admin", passwordNueva = "corta" }, Ct);
            Assert.Equal(HttpStatusCode.BadRequest, debil.StatusCode);
            Assert.Contains("La contraseña debe tener al menos 8 caracteres.", (await Json(debil)).EnumerateArray().Select(m => m.GetString()));

            var incorrecta = await cliente.PostAsJsonAsync("/auth/cambiar-password", new { passwordActual = "otra", passwordNueva = "nueva1234" }, Ct);
            Assert.Equal(HttpStatusCode.BadRequest, incorrecta.StatusCode);

            var ok = await cliente.PostAsJsonAsync("/auth/cambiar-password", new { passwordActual = "admin", passwordNueva = "nueva1234" }, Ct);
            Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
            var respuesta = await Json(ok);
            Assert.False(respuesta.GetProperty("cuenta").GetProperty("debeCambiarPassword").GetBoolean());

            //El cambio renueva el security stamp: el token anterior deja de valer y el devuelto sirve.
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/auth/me", Ct)).StatusCode);
            var renovado = host.GetTestClient();
            renovado.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", respuesta.GetProperty("token").GetString());
            Assert.Equal(HttpStatusCode.OK, (await renovado.GetAsync("/auth/me", Ct)).StatusCode);

            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(host.GetTestClient(), "admin", "admin")).StatusCode);
            var login = await LoginAsync(host.GetTestClient(), "admin", "nueva1234");
            Assert.False((await Json(login)).GetProperty("cuenta").GetProperty("debeCambiarPassword").GetBoolean());
        }

        #endregion

        #region Administracion de cuentas

        [Fact]
        public async Task Cuentas_ParaUnUsuario_403()
        {
            using var host = await HostInicializadoAsync();
            var cliente = await host.ClienteConAsync(Roles.Usuario);

            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/auth/cuentas", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden,
                (await cliente.PostAsJsonAsync("/auth/cuentas", new { usuario = "x", password = "clave1234", rol = Roles.Administrador }, Ct)).StatusCode);
        }

        [Fact]
        public async Task Cuentas_AltaYLoginDeUnUsuario()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var usuarioId = await host.CrearUsuarioAsync();

            var id = await CrearCuentaAsync(admin, "ana", Roles.Usuario, usuarioId);

            var login = await LoginAsync(host.GetTestClient(), "ana", "clave1234");
            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
            var cuenta = (await Json(login)).GetProperty("cuenta");
            Assert.Equal(id, cuenta.GetProperty("id").GetInt64());
            Assert.Equal(usuarioId, cuenta.GetProperty("usuarioId").GetInt64());
            Assert.Equal([Roles.Usuario], cuenta.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
            Assert.True(cuenta.GetProperty("debeCambiarPassword").GetBoolean());

            var lista = await Json(await admin.GetAsync("/auth/cuentas", Ct));
            Assert.Equal(["admin", "ana"], lista.EnumerateArray().Select(c => c.GetProperty("usuario").GetString()));
        }

        [Fact]
        public async Task Cuentas_AltaInvalida_400ConMensajes()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");

            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", new { usuario = "", password = "", rol = "Otro", usuarioId = 5 }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            var mensajes = (await Json(respuesta)).EnumerateArray().Select(m => m.GetString()).ToList();
            Assert.Contains("El usuario es obligatorio.", mensajes);
            Assert.Contains("La contraseña es obligatoria.", mensajes);
            Assert.Contains("No existe el Usuario 5.", mensajes);
            Assert.Contains(mensajes, m => m.StartsWith("El rol debe ser uno de"));
        }

        [Fact]
        public async Task Cuentas_UsuarioDuplicadoYUsuarioYaVinculado_400()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var usuarioId = await host.CrearUsuarioAsync();
            await CrearCuentaAsync(admin, "ana", Roles.Usuario, usuarioId);

            var duplicada = await admin.PostAsJsonAsync("/auth/cuentas", new { usuario = "ana", password = "clave1234", rol = Roles.Administrador }, Ct);
            var vinculado = await admin.PostAsJsonAsync("/auth/cuentas", new { usuario = "bea", password = "clave1234", rol = Roles.Usuario, usuarioId }, Ct);

            Assert.Contains("Ya existe una cuenta con el usuario 'ana'.", (await Json(duplicada)).EnumerateArray().Select(m => m.GetString()));
            Assert.Contains($"El Usuario {usuarioId} ya está vinculado a otra cuenta.", (await Json(vinculado)).EnumerateArray().Select(m => m.GetString()));
        }

        [Fact]
        public async Task Cuentas_BloquearImpideElLogin()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var id = await CrearCuentaAsync(admin, "ana", Roles.Usuario);

            var bloqueo = await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { rol = Roles.Usuario, bloqueada = true, usuarioId = await UsuarioIdDeAsync(admin, id) }, Ct);

            Assert.Equal(HttpStatusCode.OK, bloqueo.StatusCode);
            Assert.True((await Json(bloqueo)).GetProperty("bloqueada").GetBoolean());
            Assert.Equal(HttpStatusCode.Unauthorized, (await LoginAsync(host.GetTestClient(), "ana", "clave1234")).StatusCode);
        }

        [Fact]
        public async Task Cuentas_CambiarRol()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var id = await CrearCuentaAsync(admin, "ana", Roles.Usuario);

            var respuesta = await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { rol = Roles.Administrador, bloqueada = false }, Ct);

            Assert.Equal([Roles.Administrador], (await Json(respuesta)).GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
        }

        [Fact]
        public async Task Cuentas_NoPermiteQuedarseSinAdministradoresActivos()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var idAdmin = (await Json(await admin.GetAsync("/auth/me", Ct))).GetProperty("id").GetInt64();

            var degradar = await admin.PutAsJsonAsync($"/auth/cuentas/{idAdmin}", new { rol = Roles.Usuario, bloqueada = false, usuarioId = await host.CrearUsuarioAsync() }, Ct);
            var bloquear = await admin.PutAsJsonAsync($"/auth/cuentas/{idAdmin}", new { rol = Roles.Administrador, bloqueada = true }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, degradar.StatusCode);
            Assert.Contains("Tiene que quedar al menos un administrador activo.", (await Json(degradar)).EnumerateArray().Select(m => m.GetString()));
            Assert.Equal(HttpStatusCode.BadRequest, bloquear.StatusCode);
        }

        [Fact]
        public async Task Cuentas_NoSePuedeBorrarLaPropia()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var idAdmin = (await Json(await admin.GetAsync("/auth/me", Ct))).GetProperty("id").GetInt64();

            var respuesta = await admin.DeleteAsync($"/auth/cuentas/{idAdmin}", Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task Cuentas_BorrarYRestablecerPassword()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var id = await CrearCuentaAsync(admin, "ana", Roles.Usuario);

            var debil = await admin.PostAsJsonAsync($"/auth/cuentas/{id}/password", new { password = "123" }, Ct);
            Assert.Equal(HttpStatusCode.BadRequest, debil.StatusCode);

            Assert.Equal(HttpStatusCode.NoContent, (await admin.PostAsJsonAsync($"/auth/cuentas/{id}/password", new { password = "otra12345" }, Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await LoginAsync(host.GetTestClient(), "ana", "otra12345")).StatusCode);

            Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/auth/cuentas/{id}", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/auth/cuentas/{id}", Ct)).StatusCode);
        }

        #endregion

        #region Vinculo con un Usuario del dominio

        private static Task<int> CantidadUsuariosAsync(IHost host) =>
            host.EnDominioAsync(ctx => Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.CountAsync(ctx.Usuarios, Ct));

        [Fact]
        public async Task RolUsuario_SinVinculo_400()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");

            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", new { usuario = "ana", password = "clave1234", rol = Roles.Usuario }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Contains(MensajesSeguridad.RolUsuarioRequiereVinculo, (await Json(respuesta)).EnumerateArray().Select(m => m.GetString()));
        }

        [Fact]
        public async Task RolUsuario_ConNuevoUsuario_LoCreaYLoVincula()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");

            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", new
            {
                usuario = "ana",
                password = "clave1234",
                rol = Roles.Usuario,
                nuevoUsuario = new { nombre = "Ana", apellido = "Prueba", numeroDocumento = "30111222" }
            }, Ct);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            var usuarioId = (await Json(respuesta)).GetProperty("usuarioId").GetInt64();
            var nombre = await host.EnDominioAsync(async ctx => (await ctx.Usuarios.FindAsync([usuarioId], Ct)).Nombre);
            Assert.Equal("Ana", nombre);
        }

        [Fact]
        public async Task RolUsuario_ExistenteYNuevoALaVez_400()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var usuarioId = await host.CrearUsuarioAsync();

            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", new
            {
                usuario = "ana",
                password = "clave1234",
                rol = Roles.Usuario,
                usuarioId,
                nuevoUsuario = new { nombre = "Ana", apellido = "Prueba", numeroDocumento = "1" }
            }, Ct);

            Assert.Contains(MensajesSeguridad.VinculoDoble, (await Json(respuesta)).EnumerateArray().Select(m => m.GetString()));
        }

        [Fact]
        public async Task RolUsuario_NuevoUsuarioInvalido_400SinCrearlo()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");

            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", new
            {
                usuario = "ana",
                password = "clave1234",
                rol = Roles.Usuario,
                nuevoUsuario = new { nombre = "", apellido = "Prueba", numeroDocumento = "1" }
            }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(0, await CantidadUsuariosAsync(host));
        }

        [Fact]
        public async Task SiLaCuentaFalla_ElUsuarioNuevoSeDescarta()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");

            //Contrasena que no cumple la politica: Identity la rechaza despues de crear el Usuario del dominio.
            var respuesta = await admin.PostAsJsonAsync("/auth/cuentas", new
            {
                usuario = "ana",
                password = "corta",
                rol = Roles.Usuario,
                nuevoUsuario = new { nombre = "Ana", apellido = "Prueba", numeroDocumento = "1" }
            }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(0, await CantidadUsuariosAsync(host));
        }

        [Fact]
        public async Task PasarARolUsuario_ExigeVinculo()
        {
            using var host = await HostInicializadoAsync();
            var admin = await ClienteLogueadoAsync(host, "admin", "admin");
            var id = await CrearCuentaAsync(admin, "otro", Roles.Administrador);

            var sinVinculo = await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new { rol = Roles.Usuario, bloqueada = false }, Ct);
            var conNuevo = await admin.PutAsJsonAsync($"/auth/cuentas/{id}", new
            {
                rol = Roles.Usuario,
                bloqueada = false,
                nuevoUsuario = new { nombre = "Otro", apellido = "Prueba", numeroDocumento = "2" }
            }, Ct);

            Assert.Equal(HttpStatusCode.BadRequest, sinVinculo.StatusCode);
            Assert.Equal(HttpStatusCode.OK, conNuevo.StatusCode);
            Assert.NotEqual(JsonValueKind.Null, (await Json(conNuevo)).GetProperty("usuarioId").ValueKind);
        }

        #endregion
    }
}
