using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.TipoEntidadReparadora.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora
{
    /// <summary>
    /// Provider de fixture getters de entidades reparadoras
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="fixtureTipoEntidadReparadora"></param>
    public class EntidadReparadoraFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder,
        IFixtureTipoEntidadReparadora fixtureTipoEntidadReparadora) : IEntidadReparadoraFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de entidades reparadoras
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosEntidadReparadora>> GetFixtureGetters()
        {
            return
            [
                new EntidadReparadoraFixtureGetter(datosEntidadBuilder, fixtureTipoEntidadReparadora)
            ];
        }
    }
}
