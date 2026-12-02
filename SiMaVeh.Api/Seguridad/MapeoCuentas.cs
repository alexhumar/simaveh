using Microsoft.AspNetCore.Identity;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Conversion de cuentas a DTOs y operaciones comunes sobre resultados de Identity.
    /// </summary>
    public static class MapeoCuentas
    {
        /// <summary>
        /// Cuenta bloqueada (por un administrador o temporalmente por intentos fallidos).
        /// </summary>
        public static bool EstaBloqueada(Cuenta cuenta, DateTimeOffset ahora) => cuenta.LockoutEnd is DateTimeOffset fin && fin > ahora;

        /// <summary>
        /// DTO de la cuenta con sus roles.
        /// </summary>
        public static async Task<CuentaDto> ADtoAsync(UserManager<Cuenta> userManager, Cuenta cuenta, DateTimeOffset ahora)
        {
            var roles = (await userManager.GetRolesAsync(cuenta)).OrderBy(r => r, StringComparer.Ordinal).ToList();

            return new CuentaDto(cuenta.Id, cuenta.UserName, cuenta.Email, roles, cuenta.UsuarioId, EstaBloqueada(cuenta, ahora), cuenta.DebeCambiarPassword);
        }

        /// <summary>
        /// Mensajes de error de un resultado de Identity.
        /// </summary>
        public static IReadOnlyList<string> Errores(IdentityResult resultado) => resultado.Errors.Select(e => e.Description).ToList();
    }
}
