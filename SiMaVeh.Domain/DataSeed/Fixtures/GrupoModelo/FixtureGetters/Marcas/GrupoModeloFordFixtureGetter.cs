using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Ford
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloFordFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Ford)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(121, "Bronco",
                    (303, "2.7T", Motorizacion.Nafta)),
                Grupo(122, "Bronco Sport",
                    (304, "1.5T", Motorizacion.Nafta),
                    (305, "2.0T", Motorizacion.Nafta)),
                Grupo(123, "Courier",
                    (306, "1.3", Motorizacion.Nafta),
                    (307, "1.4", Motorizacion.Nafta),
                    (308, "1.6", Motorizacion.Nafta),
                    (309, "1.8", Motorizacion.Diesel)),
                Grupo(124, "EcoSport",
                    (310, "1.5", Motorizacion.Nafta),
                    (311, "1.6", Motorizacion.Nafta),
                    (312, "2.0", Motorizacion.Nafta),
                    (313, "1.4", Motorizacion.Diesel),
                    (314, "1.5", Motorizacion.Diesel)),
                Grupo(125, "Escort",
                    (315, "1.6", Motorizacion.Nafta),
                    (316, "1.8", Motorizacion.Nafta),
                    (317, "1.6", Motorizacion.Diesel),
                    (318, "1.8", Motorizacion.Diesel)),
                Grupo(126, "Everest",
                    (319, "2.0", Motorizacion.Diesel),
                    (320, "3.0", Motorizacion.Diesel)),
                Grupo(127, "F-100",
                    (321, "3.6", Motorizacion.Nafta),
                    (322, "4.9", Motorizacion.Nafta),
                    (323, "2.5", Motorizacion.Diesel),
                    (324, "3.9", Motorizacion.Diesel)),
                Grupo(128, "F-150",
                    (325, "3.5T", Motorizacion.Nafta),
                    (326, "5.0", Motorizacion.Nafta)),
                Grupo(129, "Falcon",
                    (327, "3.0", Motorizacion.Nafta),
                    (328, "3.6", Motorizacion.Nafta)),
                Grupo(130, "Fiesta",
                    (329, "1.3", Motorizacion.Nafta),
                    (330, "1.4", Motorizacion.Nafta),
                    (331, "1.6", Motorizacion.Nafta),
                    (332, "1.4", Motorizacion.Diesel),
                    (333, "1.8", Motorizacion.Diesel)),
                Grupo(131, "Fiesta Max",
                    (334, "1.6", Motorizacion.Nafta),
                    (335, "1.4", Motorizacion.Diesel)),
                Grupo(132, "Focus",
                    (336, "1.6", Motorizacion.Nafta),
                    (337, "1.8", Motorizacion.Nafta),
                    (338, "2.0", Motorizacion.Nafta),
                    (339, "1.8", Motorizacion.Diesel)),
                Grupo(133, "Ka",
                    (340, "1.0", Motorizacion.Nafta),
                    (341, "1.3", Motorizacion.Nafta),
                    (342, "1.5", Motorizacion.Nafta),
                    (343, "1.6", Motorizacion.Nafta)),
                Grupo(134, "Kuga",
                    (344, "2.0T", Motorizacion.Nafta),
                    (345, "2.5T", Motorizacion.Nafta),
                    (346, "2.5", Motorizacion.Hibrido)),
                Grupo(135, "Maverick",
                    (347, "2.0T", Motorizacion.Nafta),
                    (348, "2.5", Motorizacion.Hibrido)),
                Grupo(136, "Mondeo",
                    (349, "2.0", Motorizacion.Nafta),
                    (350, "2.0T", Motorizacion.Nafta),
                    (351, "2.3", Motorizacion.Nafta),
                    (352, "2.5", Motorizacion.Nafta),
                    (353, "1.8", Motorizacion.Diesel),
                    (354, "2.0", Motorizacion.Diesel),
                    (355, "2.0", Motorizacion.Hibrido)),
                Grupo(137, "Mustang",
                    (356, "5.0", Motorizacion.Nafta)),
                Grupo(138, "Orion",
                    (357, "1.8", Motorizacion.Nafta),
                    (358, "2.0", Motorizacion.Nafta)),
                Grupo(139, "Ranger",
                    (359, "2.3", Motorizacion.Nafta),
                    (360, "2.5", Motorizacion.Nafta),
                    (361, "2.0", Motorizacion.Diesel),
                    (362, "2.2", Motorizacion.Diesel),
                    (363, "2.5", Motorizacion.Diesel),
                    (364, "2.8", Motorizacion.Diesel),
                    (365, "3.0", Motorizacion.Diesel),
                    (366, "3.2", Motorizacion.Diesel)),
                Grupo(140, "Ranger Raptor",
                    (367, "3.0T", Motorizacion.Nafta),
                    (368, "2.0", Motorizacion.Diesel)),
                Grupo(141, "Sierra",
                    (369, "1.6", Motorizacion.Nafta),
                    (370, "2.3", Motorizacion.Nafta)),
                Grupo(142, "Taunus",
                    (371, "2.0", Motorizacion.Nafta),
                    (372, "2.3", Motorizacion.Nafta)),
                Grupo(143, "Territory",
                    (373, "1.5T", Motorizacion.Nafta),
                    (374, "1.8T", Motorizacion.Nafta),
                    (375, "1.5T", Motorizacion.Hibrido)),
                Grupo(144, "Transit",
                    (376, "2.0", Motorizacion.Diesel),
                    (377, "2.2", Motorizacion.Diesel),
                    (378, "2.4", Motorizacion.Diesel),
                    (379, "2.5", Motorizacion.Diesel))
            ];
        }
    }
}
