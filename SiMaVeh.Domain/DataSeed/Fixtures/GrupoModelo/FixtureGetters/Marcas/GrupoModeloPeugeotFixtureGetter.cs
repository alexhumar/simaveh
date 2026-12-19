using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Peugeot
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloPeugeotFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Peugeot)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(227, "106",
                    (574, "1.1", Motorizacion.Nafta),
                    (575, "1.4", Motorizacion.Nafta)),
                Grupo(228, "2008",
                    (576, "1.0T", Motorizacion.Nafta),
                    (577, "1.6", Motorizacion.Nafta),
                    (578, "1.6T", Motorizacion.Nafta)),
                Grupo(229, "205",
                    (579, "1.4", Motorizacion.Nafta),
                    (580, "1.6", Motorizacion.Nafta),
                    (581, "1.9", Motorizacion.Nafta),
                    (582, "1.8", Motorizacion.Diesel)),
                Grupo(230, "206",
                    (583, "1.4", Motorizacion.Nafta),
                    (584, "1.6", Motorizacion.Nafta),
                    (585, "2.0", Motorizacion.Nafta),
                    (586, "1.4", Motorizacion.Diesel),
                    (587, "1.9", Motorizacion.Diesel),
                    (588, "2.0", Motorizacion.Diesel)),
                Grupo(231, "207",
                    (589, "1.6T", Motorizacion.Nafta)),
                Grupo(232, "207 Compact",
                    (590, "1.4", Motorizacion.Nafta),
                    (591, "1.6", Motorizacion.Nafta),
                    (592, "1.4", Motorizacion.Diesel),
                    (593, "1.9", Motorizacion.Diesel)),
                Grupo(233, "208",
                    (594, "1.0T", Motorizacion.Nafta),
                    (595, "1.2", Motorizacion.Nafta),
                    (596, "1.5", Motorizacion.Nafta),
                    (597, "1.6", Motorizacion.Nafta),
                    (598, "1.6T", Motorizacion.Nafta)),
                Grupo(234, "3008",
                    (599, "1.6T", Motorizacion.Nafta),
                    (600, "1.6", Motorizacion.Diesel),
                    (601, "2.0", Motorizacion.Diesel)),
                Grupo(235, "301",
                    (602, "1.6", Motorizacion.Nafta),
                    (603, "1.6", Motorizacion.Diesel)),
                Grupo(236, "306",
                    (604, "1.6", Motorizacion.Nafta),
                    (605, "1.8", Motorizacion.Nafta),
                    (606, "2.0", Motorizacion.Nafta),
                    (607, "1.9", Motorizacion.Diesel)),
                Grupo(237, "307",
                    (608, "1.6", Motorizacion.Nafta),
                    (609, "2.0", Motorizacion.Nafta),
                    (610, "1.6", Motorizacion.Diesel),
                    (611, "2.0", Motorizacion.Diesel)),
                Grupo(238, "308",
                    (612, "1.6", Motorizacion.Nafta),
                    (613, "1.6T", Motorizacion.Nafta),
                    (614, "2.0", Motorizacion.Nafta),
                    (615, "1.6", Motorizacion.Diesel)),
                Grupo(239, "405",
                    (616, "1.6", Motorizacion.Nafta),
                    (617, "1.9", Motorizacion.Nafta),
                    (618, "2.0", Motorizacion.Nafta),
                    (619, "1.9", Motorizacion.Diesel)),
                Grupo(240, "406",
                    (620, "2.0", Motorizacion.Nafta),
                    (621, "2.0", Motorizacion.Diesel)),
                Grupo(241, "407",
                    (622, "2.0", Motorizacion.Nafta),
                    (623, "2.2", Motorizacion.Nafta),
                    (624, "3.0", Motorizacion.Nafta),
                    (625, "2.0", Motorizacion.Diesel)),
                Grupo(242, "408",
                    (626, "1.6", Motorizacion.Nafta),
                    (627, "1.6T", Motorizacion.Nafta),
                    (628, "2.0", Motorizacion.Nafta),
                    (629, "1.6", Motorizacion.Diesel)),
                Grupo(243, "5008",
                    (630, "1.6T", Motorizacion.Nafta),
                    (631, "1.6", Motorizacion.Diesel),
                    (632, "2.0", Motorizacion.Diesel)),
                Grupo(244, "504",
                    (633, "1.8", Motorizacion.Nafta),
                    (634, "2.0", Motorizacion.Nafta),
                    (635, "2.3", Motorizacion.Diesel)),
                Grupo(245, "504 Pick-up",
                    (636, "1.8", Motorizacion.Nafta),
                    (637, "2.0", Motorizacion.Nafta),
                    (638, "2.3", Motorizacion.Diesel)),
                Grupo(246, "505",
                    (639, "2.0", Motorizacion.Nafta),
                    (640, "2.2", Motorizacion.Nafta),
                    (641, "2.3", Motorizacion.Diesel),
                    (642, "2.5", Motorizacion.Diesel)),
                Grupo(247, "Boxer",
                    (643, "2.2", Motorizacion.Diesel),
                    (644, "2.3", Motorizacion.Diesel),
                    (645, "2.5", Motorizacion.Diesel),
                    (646, "2.8", Motorizacion.Diesel)),
                Grupo(248, "Expert",
                    (647, "1.6", Motorizacion.Diesel),
                    (648, "2.0", Motorizacion.Diesel)),
                Grupo(249, "Partner",
                    (649, "1.4", Motorizacion.Nafta),
                    (650, "1.6", Motorizacion.Nafta),
                    (651, "1.6", Motorizacion.Diesel),
                    (652, "1.9", Motorizacion.Diesel),
                    (653, "1.4", Motorizacion.GNC))
            ];
        }
    }
}
