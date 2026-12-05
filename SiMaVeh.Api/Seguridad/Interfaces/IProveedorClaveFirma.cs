using Microsoft.IdentityModel.Tokens;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Clave de firma de los tokens JWT.
    /// </summary>
    public interface IProveedorClaveFirma
    {
        /// <summary>
        /// Clave simetrica (HMAC-SHA256).
        /// </summary>
        SymmetricSecurityKey Clave { get; }
    }
}
