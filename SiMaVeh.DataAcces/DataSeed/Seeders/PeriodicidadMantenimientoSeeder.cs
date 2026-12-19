using SiMaVeh.Domain.DataSeed.Fixtures.PeriodicidadMantenimiento.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de periodicidad de mantenimiento default
    /// </summary>
    /// <param name="fixturePeriodicidadMantenimiento"></param>
    public class PeriodicidadMantenimientoSeeder(IFixturePeriodicidadMantenimiento fixturePeriodicidadMantenimiento) : SeederBase<PeriodicidadMantenimiento>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixturePeriodicidadMantenimiento.GetPeriodicidadesMantenimiento().Select(periodicidad => new
            {
                periodicidad.Id,
                RepuestoId = periodicidad.Repuesto.Id,
                periodicidad.Kilometros,
                periodicidad.Anios,
                EsDefault = true
            });
        }
    }
}
