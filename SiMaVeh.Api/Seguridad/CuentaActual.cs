using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Lee la cuenta del pedido actual de los claims del token.
    /// </summary>
    public class CuentaActual(IHttpContextAccessor httpContextAccessor) : ICuentaActual
    {
        private ClaimsPrincipal Principal => httpContextAccessor.HttpContext?.User;

        /// <inheritdoc/>
        public long? Id => Leer(JwtRegisteredClaimNames.Sub);

        /// <inheritdoc/>
        public long? UsuarioId => Leer(ClaimsSeguridad.UsuarioId);

        /// <inheritdoc/>
        public IReadOnlyList<string> Roles =>
            Principal?.FindAll(ClaimsSeguridad.Rol).Select(c => c.Value).ToList() ?? [];

        private long? Leer(string claim) => long.TryParse(Principal?.FindFirst(claim)?.Value, out var valor) ? valor : null;
    }
}
