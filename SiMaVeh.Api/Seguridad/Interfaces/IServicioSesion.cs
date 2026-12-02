using SiMaVeh.Api.Seguridad.Dtos;
using SiMaVeh.Api.Utils;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Sesion de la cuenta: inicio, cuenta actual y cambio de la contrasena propia.
    /// </summary>
    public interface IServicioSesion
    {
        /// <summary>
        /// Valida las credenciales y emite un token. Ante credenciales invalidas, cuenta inexistente o bloqueada
        /// el resultado es siempre el mismo (NoAutenticada).
        /// </summary>
        Task<ResultadoOperacion<RespuestaLogin>> IniciarAsync(SolicitudLogin solicitud);

        /// <summary>
        /// Cuenta de la sesion actual.
        /// </summary>
        Task<ResultadoOperacion<CuentaDto>> CuentaActualAsync();

        /// <summary>
        /// Cambia la contrasena propia. Como el cambio invalida los tokens vigentes, devuelve uno nuevo.
        /// </summary>
        Task<ResultadoOperacion<RespuestaLogin>> CambiarPasswordAsync(SolicitudCambioPassword solicitud);
    }
}
