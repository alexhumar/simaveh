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
        /// Cambia la contrasena propia. Como el cambio invalida los tokens vigentes (de acceso y de refresco), devuelve
        /// una sesion nueva.
        /// </summary>
        Task<ResultadoOperacion<RespuestaLogin>> CambiarPasswordAsync(SolicitudCambioPassword solicitud);

        /// <summary>
        /// Renueva la sesion con el token de refresco: devuelve un token de acceso y uno de refresco nuevos (el presentado
        /// deja de valer). Si no vale, NoAutenticada.
        /// </summary>
        Task<ResultadoOperacion<RespuestaLogin>> RefrescarAsync(SolicitudRefresco solicitud);

        /// <summary>
        /// Cierra la sesion del token de refresco. Siempre se completa: un token desconocido o ya revocado no cambia nada.
        /// </summary>
        Task CerrarSesionAsync(SolicitudRefresco solicitud);
    }
}
