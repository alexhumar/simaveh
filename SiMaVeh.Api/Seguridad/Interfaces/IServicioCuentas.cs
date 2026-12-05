using SiMaVeh.Api.Seguridad.Dtos;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Model.Identidad;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Administracion de cuentas de acceso y sus reglas (persona vinculada unica, al menos un administrador activo,
    /// no borrar la cuenta propia).
    /// </summary>
    public interface IServicioCuentas
    {
        /// <summary>
        /// Datos publicos de una cuenta, con sus roles.
        /// </summary>
        Task<CuentaDto> ADtoAsync(Cuenta cuenta);

        Task<IReadOnlyList<CuentaDto>> ListarAsync();

        Task<ResultadoOperacion<CuentaDto>> ObtenerAsync(long id);

        /// <summary>
        /// Crea la cuenta (la contrasena queda marcada para que el titular la cambie).
        /// </summary>
        Task<ResultadoOperacion<CuentaDto>> CrearAsync(SolicitudAltaCuenta solicitud);

        /// <summary>
        /// Modifica email, rol, bloqueo y Usuario vinculado en una sola transaccion. Si cambia algo que afecta la
        /// sesion (rol, bloqueo, Usuario vinculado), los tokens vigentes de la cuenta dejan de valer.
        /// </summary>
        Task<ResultadoOperacion<CuentaDto>> ModificarAsync(long id, SolicitudModificacionCuenta solicitud);

        /// <summary>
        /// Restablece la contrasena (queda marcada para cambiar), desbloquea si estaba bloqueada por intentos fallidos
        /// y corta las sesiones vigentes.
        /// </summary>
        Task<ResultadoOperacion> RestablecerPasswordAsync(long id, SolicitudRestablecerPassword solicitud);

        /// <summary>
        /// Borra la cuenta (sus sesiones vigentes dejan de valer).
        /// </summary>
        Task<ResultadoOperacion> BorrarAsync(long id);
    }
}
