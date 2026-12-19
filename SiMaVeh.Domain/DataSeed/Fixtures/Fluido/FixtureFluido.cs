using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Fluido
{
    /// <summary>
    /// Fixture con informacion de fluidos
    /// </summary>
    /// <param name="fluidoFixtureGettersProvider"></param>
    public class FixtureFluido(IFluidoFixtureGettersProvider fluidoFixtureGettersProvider) : IFixtureFluido
    {
        private readonly DatosEntidad[] datos =
        [
            .. fluidoFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Fluidos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosEntidad> GetFluidos()
        {
            return datos;
        }
    }
}
