using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SiMaVeh.Api.Seguridad.Interfaces;
using System;
using System.Text;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Clave simetrica de firma de los tokens, a partir de <see cref="OpcionesJwt.Clave"/>. Singleton: la usan quien
    /// emite los tokens y quien los valida.
    /// </summary>
    public class ProveedorClaveFirma(IOptions<OpcionesJwt> opciones) : IProveedorClaveFirma
    {
        private readonly Lazy<SymmetricSecurityKey> clave = new(() => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opciones.Value.Clave)));

        /// <inheritdoc/>
        public SymmetricSecurityKey Clave => clave.Value;
    }
}
