using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Fluido
{
    /// <summary>
    /// Provider de fixture getters de fluidos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    public class FluidoFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder) : IFluidoFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de fluidos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosEntidad>> GetFixtureGetters()
        {
            return
            [
                new FluidoFixtureGetter(datosEntidadBuilder)
            ];
        }
    }
}
