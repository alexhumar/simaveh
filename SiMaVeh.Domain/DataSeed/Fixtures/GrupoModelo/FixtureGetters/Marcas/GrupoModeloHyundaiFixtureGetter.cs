using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Hyundai
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloHyundaiFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Hyundai)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(160, "Atos",
                    (416, "1.0", Motorizacion.Nafta),
                    (417, "1.1", Motorizacion.Nafta)),
                Grupo(161, "Creta",
                    (418, "1.5", Motorizacion.Nafta),
                    (419, "1.6", Motorizacion.Nafta),
                    (420, "2.0", Motorizacion.Nafta)),
                Grupo(162, "H-1",
                    (421, "2.4", Motorizacion.Nafta),
                    (422, "2.5", Motorizacion.Diesel)),
                Grupo(163, "HB20",
                    (423, "1.0", Motorizacion.Nafta),
                    (424, "1.0T", Motorizacion.Nafta),
                    (425, "1.6", Motorizacion.Nafta)),
                Grupo(164, "HB20S",
                    (426, "1.0", Motorizacion.Nafta),
                    (427, "1.0T", Motorizacion.Nafta),
                    (428, "1.6", Motorizacion.Nafta)),
                Grupo(165, "i10",
                    (429, "1.2", Motorizacion.Nafta)),
                Grupo(166, "Kona",
                    (430, "1.6T", Motorizacion.Nafta),
                    (431, "2.0", Motorizacion.Nafta),
                    (432, SinCilindrada, Motorizacion.Electrico)),
                Grupo(167, "Santa Fe",
                    (433, "2.4", Motorizacion.Nafta),
                    (434, "2.7", Motorizacion.Nafta),
                    (435, "2.0", Motorizacion.Diesel),
                    (436, "2.2", Motorizacion.Diesel)),
                Grupo(168, "Tucson",
                    (437, "1.6T", Motorizacion.Nafta),
                    (438, "2.0", Motorizacion.Nafta),
                    (439, "2.7", Motorizacion.Nafta),
                    (440, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
