using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Kit.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureKit
    /// </summary>
    public interface IFixtureKit
    {
        /// <summary>
        /// Get Kits
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosKit> GetKits();
    }
}
