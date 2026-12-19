using SiMaVeh.Domain.DataSeed.Fixtures.Aceite.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Aceite
{
    /// <summary>
    /// Fixture con informacion de aceites
    /// </summary>
    /// <param name="aceiteFixtureGettersProvider"></param>
    public class FixtureAceite(IAceiteFixtureGettersProvider aceiteFixtureGettersProvider) : IFixtureAceite
    {
        private readonly DatosAceite[] datos =
        [
            .. aceiteFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Aceites
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosAceite> GetAceites()
        {
            return datos;
        }
    }
}
