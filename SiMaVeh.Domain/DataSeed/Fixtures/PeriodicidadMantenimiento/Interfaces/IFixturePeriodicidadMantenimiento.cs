using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.Interfaces
{
    /// <summary>
    /// Interfaz de FixturePeriodicidadMantenimiento
    /// </summary>
    public interface IFixturePeriodicidadMantenimiento
    {
        /// <summary>
        /// Get Periodicidades Mantenimiento
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosPeriodicidadMantenimiento> GetPeriodicidadesMantenimiento();
    }
}
