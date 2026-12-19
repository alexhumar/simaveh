using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Citroen
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloCitroenFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Citroen)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(68, "Aircross",
                    (147, "1.3", Motorizacion.Nafta)),
                Grupo(69, "Basalt",
                    (148, "1.0T", Motorizacion.Nafta),
                    (149, "1.3", Motorizacion.Nafta)),
                Grupo(70, "Berlingo",
                    (150, "1.4", Motorizacion.Nafta),
                    (151, "1.6", Motorizacion.Nafta),
                    (152, "1.6", Motorizacion.Diesel),
                    (153, "1.9", Motorizacion.Diesel)),
                Grupo(71, "C-Elysée",
                    (154, "1.6", Motorizacion.Nafta),
                    (155, "1.6", Motorizacion.Diesel)),
                Grupo(72, "C3",
                    (156, "1.0T", Motorizacion.Nafta),
                    (157, "1.2", Motorizacion.Nafta),
                    (158, "1.3", Motorizacion.Nafta),
                    (159, "1.4", Motorizacion.Nafta),
                    (160, "1.5", Motorizacion.Nafta),
                    (161, "1.6", Motorizacion.Nafta),
                    (162, "1.4", Motorizacion.Diesel)),
                Grupo(73, "C3 Aircross",
                    (163, "1.0T", Motorizacion.Nafta),
                    (164, "1.6", Motorizacion.Nafta)),
                Grupo(74, "C3 Picasso",
                    (165, "1.6", Motorizacion.Nafta)),
                Grupo(75, "C4",
                    (166, "1.6", Motorizacion.Nafta),
                    (167, "2.0", Motorizacion.Nafta),
                    (168, "1.6", Motorizacion.Diesel),
                    (169, "2.0", Motorizacion.Diesel),
                    (170, "1.2T", Motorizacion.Hibrido)),
                Grupo(76, "C4 Cactus",
                    (171, "1.2T", Motorizacion.Nafta),
                    (172, "1.6", Motorizacion.Nafta),
                    (173, "1.6T", Motorizacion.Nafta)),
                Grupo(77, "C4 Lounge",
                    (174, "1.6", Motorizacion.Nafta),
                    (175, "1.6T", Motorizacion.Nafta),
                    (176, "2.0", Motorizacion.Nafta),
                    (177, "1.6", Motorizacion.Diesel)),
                Grupo(78, "C4 Picasso",
                    (178, "1.6T", Motorizacion.Nafta),
                    (179, "2.0", Motorizacion.Nafta),
                    (180, "1.6", Motorizacion.Diesel),
                    (181, "2.0", Motorizacion.Diesel)),
                Grupo(79, "C5",
                    (182, "2.0", Motorizacion.Nafta),
                    (183, "2.0", Motorizacion.Diesel)),
                Grupo(80, "Jumper",
                    (184, "2.2", Motorizacion.Diesel),
                    (185, "2.3", Motorizacion.Diesel),
                    (186, "2.8", Motorizacion.Diesel)),
                Grupo(81, "Jumpy",
                    (187, "1.6", Motorizacion.Diesel),
                    (188, "2.0", Motorizacion.Diesel)),
                Grupo(82, "Xsara",
                    (189, "1.6", Motorizacion.Nafta),
                    (190, "1.8", Motorizacion.Nafta),
                    (191, "1.9", Motorizacion.Diesel),
                    (192, "2.0", Motorizacion.Diesel)),
                Grupo(83, "Xsara Picasso",
                    (193, "1.6", Motorizacion.Nafta),
                    (194, "2.0", Motorizacion.Nafta),
                    (195, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
