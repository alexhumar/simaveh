using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Pieza
{
    /// <summary>
    /// Provider de fixture getters de piezas
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    public class PiezaFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder) : IPiezaFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de piezas
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosPieza>> GetFixtureGetters()
        {
            return
            [
                new PiezaFixtureGetter(datosEntidadBuilder)
            ];
        }
    }
}
