using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Neumatico
{
    /// <summary>
    /// Provider de fixture getters de neumaticos
    /// </summary>
    /// <param name="marcaFixtureGetter"></param>
    public class NeumaticoFixtureGettersProvider(IMarcaFixtureGetter marcaFixtureGetter) : INeumaticoFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de neumaticos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosNeumatico>> GetFixtureGetters()
        {
            return
            [
                new NeumaticoFixtureGetter(marcaFixtureGetter)
            ];
        }
    }
}
