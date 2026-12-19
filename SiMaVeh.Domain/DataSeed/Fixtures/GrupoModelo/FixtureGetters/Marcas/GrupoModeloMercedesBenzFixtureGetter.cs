using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca MercedesBenz
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloMercedesBenzFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.MercedesBenz)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(196, "Clase A",
                    (493, "1.3T", Motorizacion.Nafta),
                    (494, "1.6", Motorizacion.Nafta),
                    (495, "1.6T", Motorizacion.Nafta),
                    (496, "1.9", Motorizacion.Nafta),
                    (497, "2.0T", Motorizacion.Nafta),
                    (498, "1.7", Motorizacion.Diesel)),
                Grupo(197, "Clase B",
                    (499, "1.6T", Motorizacion.Nafta),
                    (500, "1.7", Motorizacion.Nafta),
                    (501, "2.0", Motorizacion.Nafta)),
                Grupo(198, "Clase C",
                    (502, "1.8", Motorizacion.Nafta),
                    (503, "1.8T", Motorizacion.Nafta),
                    (504, "2.0", Motorizacion.Nafta),
                    (505, "2.0T", Motorizacion.Nafta),
                    (506, "3.5", Motorizacion.Nafta),
                    (507, "2.2", Motorizacion.Diesel),
                    (508, "1.5T", Motorizacion.Hibrido),
                    (509, "2.0T", Motorizacion.Hibrido)),
                Grupo(199, "Clase GLA",
                    (510, "1.3T", Motorizacion.Nafta),
                    (511, "1.6T", Motorizacion.Nafta),
                    (512, "2.0T", Motorizacion.Nafta),
                    (513, "2.0T", Motorizacion.Hibrido)),
                Grupo(200, "Clase GLB",
                    (514, "1.3T", Motorizacion.Nafta),
                    (515, "2.0T", Motorizacion.Hibrido)),
                Grupo(201, "Clase GLC",
                    (516, "2.0T", Motorizacion.Nafta),
                    (517, "2.0T", Motorizacion.Hibrido)),
                Grupo(202, "Sprinter",
                    (518, "2.0", Motorizacion.Diesel),
                    (519, "2.1", Motorizacion.Diesel)),
                Grupo(203, "Vito",
                    (520, "1.6", Motorizacion.Diesel),
                    (521, "2.2", Motorizacion.Diesel),
                    (522, "2.3", Motorizacion.Diesel))
            ];
        }
    }
}
