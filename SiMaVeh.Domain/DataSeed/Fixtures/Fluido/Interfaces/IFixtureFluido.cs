using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureFluido
    /// </summary>
    public interface IFixtureFluido
    {
        /// <summary>
        /// Get Fluidos
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosEntidad> GetFluidos();
    }
}
