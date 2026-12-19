using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Kit.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.Kit.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Kit
{
    /// <summary>
    /// Provider de fixture getters de kits de repuestos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    /// <param name="fixtureRepuesto"></param>
    public class KitFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter,
        IFixtureRepuesto fixtureRepuesto) : IKitFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de kits de repuestos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosKit>> GetFixtureGetters()
        {
            return
            [
                new KitFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, fixtureRepuesto)
            ];
        }
    }
}
