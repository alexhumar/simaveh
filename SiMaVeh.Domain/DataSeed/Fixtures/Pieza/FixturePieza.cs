using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Pieza
{
    /// <summary>
    /// Fixture con informacion de piezas
    /// </summary>
    /// <param name="piezaFixtureGettersProvider"></param>
    public class FixturePieza(IPiezaFixtureGettersProvider piezaFixtureGettersProvider) : IFixturePieza
    {
        private readonly DatosPieza[] datos =
        [
            .. piezaFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Piezas
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosPieza> GetPiezas()
        {
            return datos;
        }
    }
}
