using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureEntidadReparadora
    /// </summary>
    public interface IFixtureEntidadReparadora
    {
        /// <summary>
        /// Get Entidades Reparadoras
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosEntidadReparadora> GetEntidadesReparadoras();
    }
}
