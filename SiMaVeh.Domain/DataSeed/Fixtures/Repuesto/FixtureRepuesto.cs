using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Repuesto
{
    /// <summary>
    /// Fixture con informacion de repuestos
    /// </summary>
    /// <param name="repuestoFixtureGettersProvider"></param>
    public class FixtureRepuesto(IRepuestoFixtureGettersProvider repuestoFixtureGettersProvider) : IFixtureRepuesto
    {
        private readonly DatosRepuesto[] datos =
        [
            .. repuestoFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Repuestos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosRepuesto> GetRepuestos()
        {
            return datos;
        }
    }
}
