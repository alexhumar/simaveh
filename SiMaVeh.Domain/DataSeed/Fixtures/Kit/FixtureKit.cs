using SiMaVeh.Domain.DataSeed.Fixtures.Kit.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Kit
{
    /// <summary>
    /// Fixture con informacion de kits de repuestos
    /// </summary>
    /// <param name="kitFixtureGettersProvider"></param>
    public class FixtureKit(IKitFixtureGettersProvider kitFixtureGettersProvider) : IFixtureKit
    {
        private readonly DatosKit[] datos =
        [
            .. kitFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Kits
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosKit> GetKits()
        {
            return datos;
        }
    }
}
