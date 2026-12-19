using SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento
{
    /// <summary>
    /// Fixture con informacion de periodicidades de mantenimiento
    /// </summary>
    /// <param name="periodicidadMantenimientoFixtureGettersProvider"></param>
    public class FixturePeriodicidadMantenimiento(IPeriodicidadMantenimientoFixtureGettersProvider periodicidadMantenimientoFixtureGettersProvider) : IFixturePeriodicidadMantenimiento
    {
        private readonly DatosPeriodicidadMantenimiento[] datos =
        [
            .. periodicidadMantenimientoFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Periodicidades Mantenimiento
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosPeriodicidadMantenimiento> GetPeriodicidadesMantenimiento()
        {
            return datos;
        }
    }
}
