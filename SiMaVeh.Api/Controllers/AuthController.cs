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
    /// Sesion: inicio, renovacion y cierre de sesion, cuenta actual y cambio de contrasena. Esta fuera del prefijo OData.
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

        /// <summary>
        /// Renueva la sesion con el token de refresco: devuelve tokens nuevos (el de refresco presentado deja de valer).
        /// </summary>
        /// <remarks>
        /// Anonimo: se usa cuando el token de acceso ya vencio. Si el token de refresco no vale, 401.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost(UriConstants.AuthRefrescar)]
        public async Task<IActionResult> Refrescar([FromBody] SolicitudRefresco solicitud) =>
            Responder(await servicioSesion.RefrescarAsync(solicitud));

        /// <summary>
        /// Cierra la sesion: el token de refresco (y los de su cadena) dejan de valer. Siempre 204.
        /// </summary>
        /// <remarks>
        /// Anonimo, para poder cerrar aunque el token de acceso haya vencido. El token de acceso vigente sigue valiendo
        /// hasta su vencimiento (es corto).
        /// </remarks>
        [AllowAnonymous]
        [HttpPost(UriConstants.AuthCerrarSesion)]
        public async Task<IActionResult> CerrarSesion([FromBody] SolicitudRefresco solicitud)
        {
            await servicioSesion.CerrarSesionAsync(solicitud);
            return NoContent();
        }
    }
}
