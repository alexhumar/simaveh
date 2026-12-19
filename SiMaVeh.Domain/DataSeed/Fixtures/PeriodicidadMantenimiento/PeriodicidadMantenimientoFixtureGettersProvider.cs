using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento
{
    /// <summary>
    /// Provider de fixture getters de periodicidades de mantenimiento
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="fixtureRepuesto"></param>
    public class PeriodicidadMantenimientoFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder,
        IFixtureRepuesto fixtureRepuesto) : IPeriodicidadMantenimientoFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de periodicidades de mantenimiento
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosPeriodicidadMantenimiento>> GetFixtureGetters()
        {
            return
            [
                new PeriodicidadMantenimientoFixtureGetter(datosEntidadBuilder, fixtureRepuesto)
            ];
        }
    }
}
