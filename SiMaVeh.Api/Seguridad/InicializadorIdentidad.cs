using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Constants;
using SiMaVeh.DataAccess.Model.Identidad;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Crea los roles y, si no hay ningun administrador, la cuenta de administrador inicial.
    /// </summary>
    /// <remarks>
    /// La cuenta inicial (por defecto admin/admin) se crea con el hash de la contrasena asignado directamente,
    /// sin pasar por los validadores de contrasena: asi la politica sigue vigente para el resto de las cuentas.
    /// Queda marcada con <see cref="Cuenta.DebeCambiarPassword"/>.
    /// </remarks>
    public class InicializadorIdentidad(
        RoleManager<IdentityRole<long>> roleManager,
        UserManager<Cuenta> userManager,
        IOptions<OpcionesAdministradorInicial> opciones,
        ILogger<InicializadorIdentidad> logger)
    {
        private readonly OpcionesAdministradorInicial opciones = opciones.Value;

        /// <summary>
        /// Ejecuta la inicializacion. Es idempotente.
        /// </summary>
        public async Task InicializarAsync()
        {
            foreach (var rol in Roles.Todos)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole<long>(rol));
                }
            }

            var administradores = await userManager.GetUsersInRoleAsync(Roles.Administrador);
            if (administradores.Count > 0)
            {
                AdvertirSiConservaPasswordInicial(administradores.FirstOrDefault(c => c.UserName == opciones.Usuario));
                return;
            }

            var cuenta = await userManager.FindByNameAsync(opciones.Usuario);
            if (cuenta == null)
            {
                cuenta = new Cuenta { UserName = opciones.Usuario, DebeCambiarPassword = true };
                cuenta.PasswordHash = userManager.PasswordHasher.HashPassword(cuenta, opciones.Password);
                Verificar(await userManager.CreateAsync(cuenta), "crear la cuenta de administrador inicial");
            }
            Verificar(await userManager.AddToRoleAsync(cuenta, Roles.Administrador), "asignar el rol de administrador");

            logger.LogWarning(
                "Se creo la cuenta de administrador inicial '{Usuario}' con la contrasena por defecto. Cambiarla cuanto antes.",
                opciones.Usuario);
        }

        private void AdvertirSiConservaPasswordInicial(Cuenta cuenta)
        {
            if (cuenta?.PasswordHash != null
                && userManager.PasswordHasher.VerifyHashedPassword(cuenta, cuenta.PasswordHash, opciones.Password) != PasswordVerificationResult.Failed)
            {
                logger.LogWarning(
                    "La cuenta de administrador '{Usuario}' conserva la contrasena inicial. Cambiarla cuanto antes.",
                    cuenta.UserName);
            }
        }

        private static void Verificar(IdentityResult resultado, string operacion)
        {
            if (!resultado.Succeeded)
            {
                throw new System.InvalidOperationException(
                    $"No se pudo {operacion}: {string.Join(" ", resultado.Errors.Select(e => e.Description))}");
            }
        }
    }
}
