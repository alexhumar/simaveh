using SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Neumatico
{
    /// <summary>
    /// Fixture con informacion de neumaticos
    /// </summary>
    /// <param name="neumaticoFixtureGettersProvider"></param>
    public class FixtureNeumatico(INeumaticoFixtureGettersProvider neumaticoFixtureGettersProvider) : IFixtureNeumatico
    {
        private readonly DatosNeumatico[] datos =
        [
            .. neumaticoFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Neumaticos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosNeumatico> GetNeumaticos()
        {
            return datos;
        }
    }
}
