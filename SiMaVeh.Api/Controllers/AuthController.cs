using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Sesion: inicio de sesion, cuenta actual y cambio de contrasena. Esta fuera del prefijo OData.
    /// </summary>
    [Route("auth")]
    public class AuthController(
        UserManager<Cuenta> userManager,
        SignInManager<Cuenta> signInManager,
        IGeneradorToken generadorToken,
        TimeProvider reloj) : ControllerBase
    {
        private static readonly string[] CredencialesInvalidas = ["Usuario o contraseña incorrectos."];
        private static readonly string[] RequiereUsuarioContrasena = ["Ingresar usuario y contraseña."];
        private static readonly string[] ContrasenaActualNueva = ["Ingresar la contraseña actual y la nueva."];

        /// <summary>
        /// Inicia sesion y devuelve un token JWT.
        /// </summary>
        /// <remarks>Ante credenciales invalidas, cuenta bloqueada o inexistente responde siempre lo mismo (401).</remarks>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] SolicitudLogin solicitud)
        {
            if (string.IsNullOrWhiteSpace(solicitud?.Usuario) || string.IsNullOrEmpty(solicitud.Password))
            {
                return BadRequest(RequiereUsuarioContrasena);
            }

            var cuenta = await userManager.FindByNameAsync(solicitud.Usuario.Trim());
            if (cuenta == null)
            {
                return Unauthorized(CredencialesInvalidas);
            }

            var resultado = await signInManager.CheckPasswordSignInAsync(cuenta, solicitud.Password, lockoutOnFailure: true);
            if (!resultado.Succeeded)
            {
                return Unauthorized(CredencialesInvalidas);
            }

            var roles = await userManager.GetRolesAsync(cuenta);
            var token = generadorToken.Generar(cuenta, roles);

            return Ok(new RespuestaLogin(token.Token, token.ExpiraEn, await MapeoCuentas.ADtoAsync(userManager, cuenta, reloj.GetUtcNow())));
        }

        /// <summary>
        /// Cuenta de la sesion actual.
        /// </summary>
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var cuenta = await CuentaActualAsync();

            return cuenta == null ? Unauthorized() : Ok(await MapeoCuentas.ADtoAsync(userManager, cuenta, reloj.GetUtcNow()));
        }

        /// <summary>
        /// Cambia la contrasena de la cuenta actual.
        /// </summary>
        [HttpPost("cambiar-password")]
        public async Task<IActionResult> CambiarPassword([FromBody] SolicitudCambioPassword solicitud)
        {
            if (string.IsNullOrEmpty(solicitud?.PasswordActual) || string.IsNullOrEmpty(solicitud.PasswordNueva))
            {
                return BadRequest(ContrasenaActualNueva);
            }

            var cuenta = await CuentaActualAsync();
            if (cuenta == null)
            {
                return Unauthorized();
            }

            var resultado = await userManager.ChangePasswordAsync(cuenta, solicitud.PasswordActual, solicitud.PasswordNueva);
            if (!resultado.Succeeded)
            {
                return BadRequest(MapeoCuentas.Errores(resultado));
            }

            cuenta.DebeCambiarPassword = false;
            await userManager.UpdateAsync(cuenta);

            return NoContent();
        }

        private async Task<Cuenta> CuentaActualAsync()
        {
            var id = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            return id == null ? null : await userManager.FindByIdAsync(id);
        }
    }
}
