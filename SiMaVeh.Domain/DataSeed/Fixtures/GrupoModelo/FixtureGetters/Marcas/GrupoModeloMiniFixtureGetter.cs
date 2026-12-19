using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Mini
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloMiniFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Mini)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(208, "Cooper",
                    (529, "1.5T", Motorizacion.Nafta),
                    (530, "1.6", Motorizacion.Nafta),
                    (531, "1.6T", Motorizacion.Nafta),
                    (532, "2.0T", Motorizacion.Nafta),
                    (533, SinCilindrada, Motorizacion.Electrico)),
                Grupo(209, "Countryman",
                    (534, "1.5T", Motorizacion.Nafta),
                    (535, "1.6", Motorizacion.Nafta),
                    (536, "1.6T", Motorizacion.Nafta),
                    (537, "2.0T", Motorizacion.Nafta),
                    (538, "1.5T", Motorizacion.Hibrido))
            ];
        }
    }
}
