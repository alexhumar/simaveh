using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Renault
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloRenaultFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Renault)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(253, "Alaskan",
                    (660, "2.3", Motorizacion.Diesel)),
                Grupo(254, "Arkana",
                    (661, "1.3T", Motorizacion.Nafta),
                    (662, "1.6", Motorizacion.Hibrido)),
                Grupo(255, "Boreal",
                    (663, "1.3T", Motorizacion.Nafta)),
                Grupo(256, "Captur",
                    (664, "1.3T", Motorizacion.Nafta),
                    (665, "1.6", Motorizacion.Nafta),
                    (666, "2.0", Motorizacion.Nafta)),
                Grupo(257, "Clio",
                    (667, "1.2", Motorizacion.Nafta),
                    (668, "1.4", Motorizacion.Nafta),
                    (669, "1.6", Motorizacion.Nafta),
                    (670, "1.5", Motorizacion.Diesel),
                    (671, "1.9", Motorizacion.Diesel)),
                Grupo(258, "Clio Mío",
                    (672, "1.2", Motorizacion.Nafta)),
                Grupo(259, "Duster",
                    (673, "1.3T", Motorizacion.Nafta),
                    (674, "1.6", Motorizacion.Nafta),
                    (675, "2.0", Motorizacion.Nafta)),
                Grupo(260, "Express",
                    (676, "1.4", Motorizacion.Nafta),
                    (677, "1.6", Motorizacion.Nafta),
                    (678, "1.9", Motorizacion.Diesel)),
                Grupo(261, "Fluence",
                    (679, "1.6", Motorizacion.Nafta),
                    (680, "2.0", Motorizacion.Nafta),
                    (681, "2.0T", Motorizacion.Nafta)),
                Grupo(262, "Kangoo",
                    (682, "1.2", Motorizacion.Nafta),
                    (683, "1.6", Motorizacion.Nafta),
                    (684, "1.5", Motorizacion.Diesel),
                    (685, "1.9", Motorizacion.Diesel),
                    (686, "1.6", Motorizacion.GNC),
                    (687, SinCilindrada, Motorizacion.Electrico)),
                Grupo(263, "Kardian",
                    (688, "1.0T", Motorizacion.Nafta)),
                Grupo(264, "Koleos",
                    (689, "2.5", Motorizacion.Nafta),
                    (690, "1.5T", Motorizacion.Hibrido)),
                Grupo(265, "Kwid",
                    (691, "1.0", Motorizacion.Nafta),
                    (692, SinCilindrada, Motorizacion.Electrico)),
                Grupo(266, "Laguna",
                    (693, "1.8", Motorizacion.Nafta),
                    (694, "2.0", Motorizacion.Nafta),
                    (695, "3.0", Motorizacion.Nafta),
                    (696, "2.2", Motorizacion.Diesel)),
                Grupo(267, "Logan",
                    (697, "1.6", Motorizacion.Nafta),
                    (698, "1.5", Motorizacion.Diesel)),
                Grupo(268, "Master",
                    (699, "2.3", Motorizacion.Diesel),
                    (700, "2.5", Motorizacion.Diesel),
                    (701, "2.8", Motorizacion.Diesel)),
                Grupo(269, "Mégane",
                    (702, "1.6", Motorizacion.Nafta),
                    (703, "2.0", Motorizacion.Nafta),
                    (704, "2.0T", Motorizacion.Nafta),
                    (705, "1.5", Motorizacion.Diesel),
                    (706, "1.9", Motorizacion.Diesel),
                    (707, "1.6", Motorizacion.GNC),
                    (708, SinCilindrada, Motorizacion.Electrico)),
                Grupo(270, "Niágara",
                    (709, "1.3T", Motorizacion.Nafta)),
                Grupo(271, "Oroch",
                    (710, "1.3T", Motorizacion.Nafta),
                    (711, "1.6", Motorizacion.Nafta),
                    (712, "2.0", Motorizacion.Nafta)),
                Grupo(272, "R6",
                    (713, "1.1", Motorizacion.Nafta),
                    (714, "1.4", Motorizacion.Nafta)),
                Grupo(273, "R9",
                    (715, "1.4", Motorizacion.Nafta),
                    (716, "1.6", Motorizacion.Nafta)),
                Grupo(274, "R11",
                    (717, "1.4", Motorizacion.Nafta),
                    (718, "1.6", Motorizacion.Nafta)),
                Grupo(275, "R12",
                    (719, "1.3", Motorizacion.Nafta),
                    (720, "1.4", Motorizacion.Nafta),
                    (721, "1.6", Motorizacion.Nafta)),
                Grupo(276, "R18",
                    (722, "1.4", Motorizacion.Nafta),
                    (723, "1.6", Motorizacion.Nafta),
                    (724, "2.0", Motorizacion.Nafta),
                    (725, "2.1", Motorizacion.Diesel)),
                Grupo(277, "R19",
                    (726, "1.6", Motorizacion.Nafta),
                    (727, "1.7", Motorizacion.Nafta),
                    (728, "1.8", Motorizacion.Nafta),
                    (729, "1.9", Motorizacion.Diesel)),
                Grupo(278, "Sandero",
                    (730, "1.6", Motorizacion.Nafta),
                    (731, "2.0", Motorizacion.Nafta),
                    (732, "1.5", Motorizacion.Diesel)),
                Grupo(279, "Sandero Stepway",
                    (733, "1.6", Motorizacion.Nafta)),
                Grupo(280, "Scénic",
                    (734, "1.6", Motorizacion.Nafta),
                    (735, "2.0", Motorizacion.Nafta),
                    (736, "1.9", Motorizacion.Diesel)),
                Grupo(281, "Symbol",
                    (737, "1.6", Motorizacion.Nafta)),
                Grupo(282, "Trafic",
                    (738, "1.4", Motorizacion.Nafta),
                    (739, "1.9", Motorizacion.Diesel),
                    (740, "2.1", Motorizacion.Diesel),
                    (741, "2.2", Motorizacion.Diesel)),
                Grupo(283, "Twingo",
                    (742, "1.2", Motorizacion.Nafta))
            ];
        }
    }
}
