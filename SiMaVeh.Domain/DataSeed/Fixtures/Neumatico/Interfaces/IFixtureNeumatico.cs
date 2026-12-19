using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureNeumatico
    /// </summary>
    public interface IFixtureNeumatico
    {
        /// <summary>
        /// Get Neumaticos
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosNeumatico> GetNeumaticos();
    }
}
