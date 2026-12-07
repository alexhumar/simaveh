using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Dtos;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Sesion: inicio de sesion, cuenta actual y cambio de contrasena. Esta fuera del prefijo OData.
    /// La logica esta en <see cref="IServicioSesion"/>.
    /// </summary>
    [Route(UriConstants.Auth)]
    public class AuthController(IServicioSesion servicioSesion) : ControllerConResultados
    {
        /// <summary>
        /// Inicia sesion y devuelve un token JWT.
        /// </summary>
        /// <remarks>
        /// Ante credenciales invalidas, cuenta bloqueada o inexistente responde siempre lo mismo (401).
        /// Los intentos por IP estan limitados (<see cref="PoliticaLimiteLogin"/>): al superarlos, 429.
        /// </remarks>
        [AllowAnonymous]
        [EnableRateLimiting(PoliticaLimiteLogin.Nombre)]
        [HttpPost(UriConstants.AuthLogin)]
        public async Task<IActionResult> Login([FromBody] SolicitudLogin solicitud) =>
            Responder(await servicioSesion.IniciarAsync(solicitud));

        /// <summary>
        /// Cuenta de la sesion actual.
        /// </summary>
        [HttpGet(UriConstants.AuthMe)]
        public async Task<IActionResult> Me() => Responder(await servicioSesion.CuentaActualAsync());

        /// <summary>
        /// Cambia la contrasena de la cuenta actual y devuelve un token nuevo (el anterior deja de valer).
        /// </summary>
        [HttpPost(UriConstants.AuthCambiarPassword)]
        public async Task<IActionResult> CambiarPassword([FromBody] SolicitudCambioPassword solicitud) =>
            Responder(await servicioSesion.CambiarPasswordAsync(solicitud));
    }
}
