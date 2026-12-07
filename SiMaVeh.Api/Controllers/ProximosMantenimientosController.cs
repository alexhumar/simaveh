using Microsoft.AspNetCore.Mvc;
using SiMaVeh.Api.Avisos.Interfaces;
using SiMaVeh.Api.Constants;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Proximos mantenimientos de los vehiculos de la cuenta actual (el Administrador ve los de todos). Esta fuera del prefijo
    /// OData. La logica esta en <see cref="IServicioProximosMantenimientos"/>.
    /// </summary>
    [Route(UriConstants.ProximosMantenimientos)]
    public class ProximosMantenimientosController(IServicioProximosMantenimientos servicio) : ControllerConResultados
    {
        /// <summary>
        /// Lista los proximos mantenimientos, ordenados por urgencia. Con vehiculoId, solo los de ese vehiculo
        /// (404 si no existe o es ajeno).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery] long? vehiculoId) => Responder(await servicio.ListarAsync(vehiculoId));
    }
}
