using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureRepuesto
    /// </summary>
    public interface IFixtureRepuesto
    {
        /// <summary>
        /// Get Repuestos
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosRepuesto> GetRepuestos();
    }
}
