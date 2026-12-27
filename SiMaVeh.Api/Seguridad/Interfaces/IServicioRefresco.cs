using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Model.Identidad;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Tokens de refresco rotativos: con uno vigente se obtiene un token de acceso nuevo sin volver a iniciar sesion.
    /// </summary>
    public interface IServicioRefresco
    {
        /// <summary>
        /// Emite el token de refresco de una sesion nueva (inicio de sesion o cambio de contrasena).
        /// </summary>
        Task<TokenEmitido> EmitirAsync(Cuenta cuenta);

        /// <summary>
        /// Canjea un token de refresco por el siguiente de su sesion: el presentado deja de valer. Falla (NoAutenticada)
        /// si no existe, vencio, fue revocado o reemplazado, o si la cuenta cambio (contrasena, rol, bloqueo o borrado).
        /// Presentar uno ya reemplazado revoca toda la sesion, salvo dentro del margen de gracia.
        /// </summary>
        Task<ResultadoOperacion<CanjeRefresco>> CanjearAsync(string token);

        /// <summary>
        /// Revoca la sesion del token (cierre de sesion). Un token desconocido no hace nada.
        /// </summary>
        Task RevocarAsync(string token);
    }
}
