using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca GreatWall
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloGreatWallFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.GreatWall)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(148, "Ora 03",
                    (384, SinCilindrada, Motorizacion.Electrico)),
                Grupo(149, "Wingle 7",
                    (385, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
