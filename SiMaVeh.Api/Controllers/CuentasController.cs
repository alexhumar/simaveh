using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Dtos;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Administracion de cuentas de acceso (solo administradores). Esta fuera del prefijo OData.
    /// Las reglas estan en <see cref="IServicioCuentas"/>.
    /// </summary>
    [Route(UriConstants.AuthCuentas)]
    [Authorize(Roles = Roles.Administrador)]
    public class CuentasController(IServicioCuentas servicioCuentas) : ControllerConResultados
    {
        /// <summary>
        /// Lista las cuentas.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await servicioCuentas.ListarAsync());

        /// <summary>
        /// Obtiene una cuenta.
        /// </summary>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> Get(long id) => Responder(await servicioCuentas.ObtenerAsync(id));

        /// <summary>
        /// Crea una cuenta. La contrasena queda marcada para que el titular la cambie.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SolicitudAltaCuenta solicitud)
        {
            var resultado = await servicioCuentas.CrearAsync(solicitud);

            return Responder(resultado, () => Created($"/{UriConstants.AuthCuentas}/{resultado.Valor.Id}", resultado.Valor));
        }

        /// <summary>
        /// Modifica email, rol, bloqueo y Usuario vinculado de una cuenta.
        /// </summary>
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Put(long id, [FromBody] SolicitudModificacionCuenta solicitud) =>
            Responder(await servicioCuentas.ModificarAsync(id, solicitud));

        /// <summary>
        /// Restablece la contrasena de una cuenta (queda marcada para que el titular la cambie).
        /// </summary>
        [HttpPost("{id:long}/" + UriConstants.AuthCuentasPassword)]
        public async Task<IActionResult> RestablecerPassword(long id, [FromBody] SolicitudRestablecerPassword solicitud) =>
            Responder(await servicioCuentas.RestablecerPasswordAsync(id, solicitud), NoContent);

        /// <summary>
        /// Borra una cuenta. No se puede borrar la propia ni el ultimo administrador activo.
        /// </summary>
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id) => Responder(await servicioCuentas.BorrarAsync(id), NoContent);
    }
}
