using SiMaVeh.DataAccess.Model.Identidad;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Emite los tokens JWT de acceso.
    /// </summary>
    public interface IGeneradorToken
    {
        /// <summary>
        /// Genera un token para la cuenta con sus roles. Incluye su security stamp: si cambia, el token deja de valer.
        /// </summary>
        TokenEmitido Generar(Cuenta cuenta, IEnumerable<string> roles);
    }
}
