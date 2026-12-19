using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca MG
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloMGFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.MG)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(204, "MG HS",
                    (523, "1.5T", Motorizacion.Hibrido)),
                Grupo(205, "MG3",
                    (524, "1.5", Motorizacion.Nafta),
                    (525, "1.5", Motorizacion.Hibrido)),
                Grupo(206, "MG4",
                    (526, SinCilindrada, Motorizacion.Electrico)),
                Grupo(207, "MG ZS",
                    (527, "1.5", Motorizacion.Nafta),
                    (528, "1.5", Motorizacion.Hibrido))
            ];
        }
    }
}
