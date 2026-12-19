using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.FixtureGetters;
using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Repuesto
{
    /// <summary>
    /// Provider de fixture getters de repuestos
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    /// <param name="fixtureFluido"></param>
    /// <param name="fixturePieza"></param>
    public class RepuestoFixtureGettersProvider(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter,
        IFixtureFluido fixtureFluido,
        IFixturePieza fixturePieza) : IRepuestoFixtureGettersProvider
    {
        /// <summary>
        /// Retorna los fixture getters de repuestos
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IFixtureGetter<DatosRepuesto>> GetFixtureGetters()
        {
            return
            [
                new RepuestoFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, fixtureFluido, fixturePieza)
            ];
        }
    }
}
