using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca BMW
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloBMWFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.BMW)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(9, "Serie 1",
                    (26, "1.5T", Motorizacion.Nafta),
                    (27, "1.6", Motorizacion.Nafta),
                    (28, "1.6T", Motorizacion.Nafta),
                    (29, "2.0", Motorizacion.Nafta),
                    (30, "2.0T", Motorizacion.Nafta),
                    (31, "3.0T", Motorizacion.Nafta)),
                Grupo(10, "Serie 2",
                    (32, "2.0T", Motorizacion.Nafta),
                    (33, "3.0T", Motorizacion.Nafta)),
                Grupo(11, "Serie 3",
                    (34, "1.6T", Motorizacion.Nafta),
                    (35, "2.0", Motorizacion.Nafta),
                    (36, "2.0T", Motorizacion.Nafta),
                    (37, "2.5", Motorizacion.Nafta),
                    (38, "3.0T", Motorizacion.Nafta),
                    (39, "2.0", Motorizacion.Diesel)),
                Grupo(12, "Serie 4",
                    (40, "2.0T", Motorizacion.Nafta),
                    (41, "3.0T", Motorizacion.Nafta)),
                Grupo(13, "Serie 5",
                    (42, "2.0T", Motorizacion.Nafta),
                    (43, "2.5", Motorizacion.Nafta)),
                Grupo(14, "X1",
                    (44, "1.5T", Motorizacion.Nafta),
                    (45, "2.0", Motorizacion.Nafta),
                    (46, "2.0T", Motorizacion.Nafta)),
                Grupo(15, "X2",
                    (47, "2.0T", Motorizacion.Nafta)),
                Grupo(16, "X3",
                    (48, "2.0T", Motorizacion.Nafta),
                    (49, "2.5", Motorizacion.Nafta),
                    (50, "3.0T", Motorizacion.Nafta),
                    (51, "2.0", Motorizacion.Diesel),
                    (52, "2.0T", Motorizacion.Hibrido))
            ];
        }
    }
}
