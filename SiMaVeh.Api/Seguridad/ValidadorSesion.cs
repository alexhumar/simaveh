using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.JsonWebTokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Compara el security stamp del token con el de la cuenta. El stamp vigente se guarda en cache unos segundos para
    /// no consultar la base en cada pedido; los cambios hechos por <see cref="ServicioCuentas"/> y
    /// <see cref="ServicioSesion"/> la invalidan, asi que tienen efecto inmediato.
    /// </summary>
    public class ValidadorSesion(UserManager<Cuenta> userManager, IMemoryCache cache) : IValidadorSesion
    {
        private static readonly TimeSpan DuracionCache = TimeSpan.FromSeconds(30);

        /// <inheritdoc/>
        public async Task<bool> EsValidaAsync(ClaimsPrincipal principal)
        {
            var id = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var sello = principal.FindFirst(ClaimsSeguridad.SelloSeguridad)?.Value;
            if (!long.TryParse(id, out var cuentaId) || string.IsNullOrEmpty(sello))
            {
                return false;
            }

            var selloActual = await cache.GetOrCreateAsync(Clave(cuentaId), async entrada =>
            {
                entrada.AbsoluteExpirationRelativeToNow = DuracionCache;
                //Cuenta borrada: string vacio (nunca coincide con un sello).
                return (await userManager.FindByIdAsync(id))?.SecurityStamp ?? string.Empty;
            });

            return selloActual == sello;
        }

        /// <inheritdoc/>
        public void Invalidar(long cuentaId) => cache.Remove(Clave(cuentaId));

        private static string Clave(long cuentaId) => $"sello-cuenta:{cuentaId}";
    }
}
