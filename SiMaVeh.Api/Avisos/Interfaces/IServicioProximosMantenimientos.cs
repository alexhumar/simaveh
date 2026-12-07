using SiMaVeh.Api.Avisos.Dtos;
using SiMaVeh.Api.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Avisos.Interfaces
{
    /// <summary>
    /// Proximos mantenimientos de los vehiculos visibles para la cuenta actual.
    /// </summary>
    public interface IServicioProximosMantenimientos
    {
        /// <summary>
        /// Lista los proximos mantenimientos ordenados por urgencia: primero los vencidos, despues los proximos y al final
        /// los que estan al dia; dentro de cada estado, por dias y despues por kilometros restantes.
        /// </summary>
        /// <param name="vehiculoId">Id de un vehiculo, o null para todos. Si no existe o es ajeno: NoEncontrada.</param>
        /// <returns></returns>
        Task<ResultadoOperacion<IReadOnlyList<ProximoMantenimientoDto>>> ListarAsync(long? vehiculoId);
    }
}
