using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Administracion de cuentas de acceso (solo administradores). Esta fuera del prefijo OData.
    /// </summary>
    [Route("auth/cuentas")]
    [Authorize(Roles = Roles.Administrador)]
    public class CuentasController(
        UserManager<Cuenta> userManager,
        IRepository<Usuario, long> usuarios,
        TimeProvider reloj) : ControllerBase
    {
        /// <summary>
        /// Lista las cuentas.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var cuentas = await userManager.Users.OrderBy(c => c.UserName).ToListAsync();
            var resultado = new List<CuentaDto>();
            foreach (var cuenta in cuentas)
            {
                resultado.Add(await ADtoAsync(cuenta));
            }

            return Ok(resultado);
        }

        /// <summary>
        /// Obtiene una cuenta.
        /// </summary>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> Get(long id)
        {
            var cuenta = await userManager.FindByIdAsync(id.ToString());

            return cuenta == null ? NotFound() : Ok(await ADtoAsync(cuenta));
        }

        /// <summary>
        /// Crea una cuenta. La contrasena queda marcada para que el titular la cambie.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SolicitudAltaCuenta solicitud)
        {
            var errores = new List<string>();
            if (string.IsNullOrWhiteSpace(solicitud?.Usuario)) errores.Add("El usuario es obligatorio.");
            if (string.IsNullOrEmpty(solicitud?.Password)) errores.Add("La contraseña es obligatoria.");
            ValidarRol(solicitud?.Rol, errores);
            await ValidarUsuarioVinculadoAsync(solicitud?.UsuarioId, null, errores);
            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            var cuenta = new Cuenta
            {
                UserName = solicitud.Usuario.Trim(),
                Email = Normalizar(solicitud.Email),
                UsuarioId = solicitud.UsuarioId,
                DebeCambiarPassword = true
            };
            var resultado = await userManager.CreateAsync(cuenta, solicitud.Password);
            if (!resultado.Succeeded)
            {
                return BadRequest(MapeoCuentas.Errores(resultado));
            }
            await userManager.AddToRoleAsync(cuenta, solicitud.Rol);

            return Created($"/auth/cuentas/{cuenta.Id}", await ADtoAsync(cuenta));
        }

        /// <summary>
        /// Modifica email, rol, bloqueo y Usuario vinculado de una cuenta.
        /// </summary>
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Put(long id, [FromBody] SolicitudModificacionCuenta solicitud)
        {
            var cuenta = await userManager.FindByIdAsync(id.ToString());
            if (cuenta == null)
            {
                return NotFound();
            }

            var errores = new List<string>();
            ValidarRol(solicitud?.Rol, errores);
            await ValidarUsuarioVinculadoAsync(solicitud?.UsuarioId, cuenta.Id, errores);
            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            var dejaDeSerAdministradorActivo = await EsAdministradorActivoAsync(cuenta)
                && (solicitud.Rol != Roles.Administrador || solicitud.Bloqueada);
            if (dejaDeSerAdministradorActivo && await CantidadAdministradoresActivosAsync() <= 1)
            {
                return BadRequest(new[] { "Tiene que quedar al menos un administrador activo." });
            }

            cuenta.Email = Normalizar(solicitud.Email);
            cuenta.UsuarioId = solicitud.UsuarioId;
            cuenta.LockoutEnabled = true;
            cuenta.LockoutEnd = solicitud.Bloqueada ? DateTimeOffset.MaxValue : null;
            var resultado = await userManager.UpdateAsync(cuenta);
            if (!resultado.Succeeded)
            {
                return BadRequest(MapeoCuentas.Errores(resultado));
            }

            var rolesActuales = await userManager.GetRolesAsync(cuenta);
            if (!rolesActuales.SequenceEqual([solicitud.Rol]))
            {
                await userManager.RemoveFromRolesAsync(cuenta, rolesActuales);
                await userManager.AddToRoleAsync(cuenta, solicitud.Rol);
            }

            return Ok(await ADtoAsync(cuenta));
        }

        /// <summary>
        /// Restablece la contrasena de una cuenta (queda marcada para que el titular la cambie) y la desbloquea
        /// si estaba bloqueada por intentos fallidos.
        /// </summary>
        [HttpPost("{id:long}/password")]
        public async Task<IActionResult> RestablecerPassword(long id, [FromBody] SolicitudRestablecerPassword solicitud)
        {
            var cuenta = await userManager.FindByIdAsync(id.ToString());
            if (cuenta == null)
            {
                return NotFound();
            }
            if (string.IsNullOrEmpty(solicitud?.Password))
            {
                return BadRequest(new[] { "La contraseña es obligatoria." });
            }

            //Se valida con la politica de contrasenas y se asigna el hash (no hacen falta tokens de restablecimiento).
            var errores = new List<string>();
            foreach (var validador in userManager.PasswordValidators)
            {
                errores.AddRange(MapeoCuentas.Errores(await validador.ValidateAsync(userManager, cuenta, solicitud.Password)));
            }
            if (errores.Count > 0)
            {
                return BadRequest(errores);
            }

            cuenta.PasswordHash = userManager.PasswordHasher.HashPassword(cuenta, solicitud.Password);
            await userManager.UpdateSecurityStampAsync(cuenta);
            cuenta.DebeCambiarPassword = true;
            cuenta.AccessFailedCount = 0;
            if (cuenta.LockoutEnd != DateTimeOffset.MaxValue)
            {
                cuenta.LockoutEnd = null;
            }
            await userManager.UpdateAsync(cuenta);

            return NoContent();
        }

        /// <summary>
        /// Borra una cuenta. No se puede borrar la propia ni el ultimo administrador activo.
        /// </summary>
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id)
        {
            var cuenta = await userManager.FindByIdAsync(id.ToString());
            if (cuenta == null)
            {
                return NotFound();
            }
            if (User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value == cuenta.Id.ToString())
            {
                return BadRequest(new[] { "No se puede borrar la cuenta propia." });
            }
            if (await EsAdministradorActivoAsync(cuenta) && await CantidadAdministradoresActivosAsync() <= 1)
            {
                return BadRequest(new[] { "Tiene que quedar al menos un administrador activo." });
            }

            await userManager.DeleteAsync(cuenta);

            return NoContent();
        }

        private Task<CuentaDto> ADtoAsync(Cuenta cuenta) => MapeoCuentas.ADtoAsync(userManager, cuenta, reloj.GetUtcNow());

        private static string Normalizar(string email) => string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        private static void ValidarRol(string rol, List<string> errores)
        {
            if (!Roles.Todos.Contains(rol))
            {
                errores.Add($"El rol debe ser uno de: {string.Join(", ", Roles.Todos)}.");
            }
        }

        private async Task ValidarUsuarioVinculadoAsync(long? usuarioId, long? cuentaId, List<string> errores)
        {
            if (usuarioId is not long id)
            {
                return;
            }
            if (await usuarios.FindAsync(id) == null)
            {
                errores.Add($"No existe el Usuario {id}.");
            }
            else if (await userManager.Users.AnyAsync(c => c.UsuarioId == id && c.Id != cuentaId))
            {
                errores.Add($"El Usuario {id} ya está vinculado a otra cuenta.");
            }
        }

        private async Task<bool> EsAdministradorActivoAsync(Cuenta cuenta) =>
            !MapeoCuentas.EstaBloqueada(cuenta, reloj.GetUtcNow()) && await userManager.IsInRoleAsync(cuenta, Roles.Administrador);

        private async Task<int> CantidadAdministradoresActivosAsync()
        {
            var ahora = reloj.GetUtcNow();

            return (await userManager.GetUsersInRoleAsync(Roles.Administrador)).Count(c => !MapeoCuentas.EstaBloqueada(c, ahora));
        }
    }
}
