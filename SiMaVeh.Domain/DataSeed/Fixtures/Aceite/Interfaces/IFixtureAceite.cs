using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Aceite.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureAceite
    /// </summary>
    public interface IFixtureAceite
    {
        /// <summary>
        /// Get Aceites
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosAceite> GetAceites();
    }
}
