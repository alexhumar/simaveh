using SiMaVeh.Domain.DataSeed.Fixtures.Aceite.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.Aceite.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Aceite
{
    /// <summary>
    /// Provider de fixture getters de aceites
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    public class AceiteFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder) : IAceiteFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de aceites
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosAceite>> GetFixtureGetters()
        {
            return
            [
                new AceiteFixtureGetter(datosEntidadBuilder)
            ];
        }
    }
}
