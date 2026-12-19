using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Audi
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloAudiFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Audi)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(1, "A1",
                    (1, "1.0T", Motorizacion.Nafta),
                    (2, "1.2T", Motorizacion.Nafta),
                    (3, "1.4T", Motorizacion.Nafta)),
                Grupo(2, "A3",
                    (4, "1.4T", Motorizacion.Nafta),
                    (5, "1.6", Motorizacion.Nafta),
                    (6, "1.8T", Motorizacion.Nafta),
                    (7, "2.0", Motorizacion.Nafta),
                    (8, "2.0T", Motorizacion.Nafta),
                    (9, "1.9", Motorizacion.Diesel),
                    (10, "2.0", Motorizacion.Diesel)),
                Grupo(3, "A4",
                    (11, "1.8", Motorizacion.Nafta),
                    (12, "1.8T", Motorizacion.Nafta),
                    (13, "2.0", Motorizacion.Nafta),
                    (14, "2.0T", Motorizacion.Nafta),
                    (15, "1.9", Motorizacion.Diesel),
                    (16, "2.0", Motorizacion.Diesel)),
                Grupo(4, "A5",
                    (17, "2.0T", Motorizacion.Nafta)),
                Grupo(5, "Q3",
                    (18, "1.4T", Motorizacion.Nafta),
                    (19, "2.0T", Motorizacion.Nafta)),
                Grupo(6, "Q5",
                    (20, "2.0T", Motorizacion.Nafta),
                    (21, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
