using System.Security.Claims;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Verifica que un token (ya validado en firma y vencimiento) siga correspondiendo al estado actual de la cuenta.
    /// </summary>
    public interface IValidadorSesion
    {
        /// <summary>
        /// La cuenta existe y su security stamp coincide con el del token. Si se borro, se bloqueo, se le cambio el rol
        /// o la contrasena, el stamp cambio y la sesion deja de ser valida.
        /// </summary>
        Task<bool> EsValidaAsync(ClaimsPrincipal principal);

        /// <summary>
        /// Descarta el estado en cache de la cuenta, para que un cambio tenga efecto en el proximo pedido.
        /// </summary>
        void Invalidar(long cuentaId);
    }
}
