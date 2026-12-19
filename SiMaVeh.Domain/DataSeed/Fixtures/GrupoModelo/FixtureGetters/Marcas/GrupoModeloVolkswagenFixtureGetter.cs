using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Volkswagen
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloVolkswagenFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Volkswagen)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(304, "VW 1500",
                    (799, "1.5", Motorizacion.Nafta),
                    (800, "1.8", Motorizacion.Nafta)),
                Grupo(305, "Amarok",
                    (801, "2.0", Motorizacion.Diesel),
                    (802, "3.0", Motorizacion.Diesel)),
                Grupo(306, "Bora",
                    (803, "1.8T", Motorizacion.Nafta),
                    (804, "2.0", Motorizacion.Nafta),
                    (805, "1.9", Motorizacion.Diesel)),
                Grupo(307, "Caddy",
                    (806, "1.6", Motorizacion.Nafta),
                    (807, "1.9", Motorizacion.Diesel)),
                Grupo(308, "CrossFox",
                    (808, "1.6", Motorizacion.Nafta)),
                Grupo(309, "Fox",
                    (809, "1.6", Motorizacion.Nafta)),
                Grupo(310, "Gacel",
                    (810, "1.6", Motorizacion.Nafta),
                    (811, "1.8", Motorizacion.Nafta)),
                Grupo(311, "Gol",
                    (812, "1.0", Motorizacion.Nafta),
                    (813, "1.4", Motorizacion.Nafta),
                    (814, "1.6", Motorizacion.Nafta),
                    (815, "1.8", Motorizacion.Nafta),
                    (816, "2.0", Motorizacion.Nafta),
                    (817, "1.6", Motorizacion.Diesel),
                    (818, "1.9", Motorizacion.Diesel)),
                Grupo(312, "Gol Country",
                    (819, "1.4", Motorizacion.Nafta),
                    (820, "1.6", Motorizacion.Nafta),
                    (821, "1.9", Motorizacion.Diesel)),
                Grupo(313, "Gol Trend",
                    (822, "1.6", Motorizacion.Nafta)),
                Grupo(314, "Golf",
                    (823, "1.4T", Motorizacion.Nafta),
                    (824, "1.6", Motorizacion.Nafta),
                    (825, "1.8", Motorizacion.Nafta),
                    (826, "1.8T", Motorizacion.Nafta),
                    (827, "2.0", Motorizacion.Nafta),
                    (828, "2.0T", Motorizacion.Nafta),
                    (829, "1.9", Motorizacion.Diesel)),
                Grupo(315, "Nivus",
                    (830, "1.0T", Motorizacion.Nafta)),
                Grupo(316, "Passat",
                    (831, "1.8", Motorizacion.Nafta),
                    (832, "1.8T", Motorizacion.Nafta),
                    (833, "2.0", Motorizacion.Nafta),
                    (834, "2.0T", Motorizacion.Nafta),
                    (835, "2.0", Motorizacion.Diesel)),
                Grupo(317, "Pointer",
                    (836, "1.8", Motorizacion.Nafta),
                    (837, "2.0", Motorizacion.Nafta)),
                Grupo(318, "Polo",
                    (838, "1.0T", Motorizacion.Nafta),
                    (839, "1.4T", Motorizacion.Nafta),
                    (840, "1.6", Motorizacion.Nafta)),
                Grupo(319, "Polo Classic",
                    (841, "1.6", Motorizacion.Nafta),
                    (842, "1.9", Motorizacion.Diesel)),
                Grupo(320, "Saveiro",
                    (843, "1.6", Motorizacion.Nafta),
                    (844, "1.8", Motorizacion.Nafta),
                    (845, "1.6", Motorizacion.Diesel),
                    (846, "1.9", Motorizacion.Diesel)),
                Grupo(321, "Scirocco",
                    (847, "1.4T", Motorizacion.Nafta),
                    (848, "2.0T", Motorizacion.Nafta)),
                Grupo(322, "Senda",
                    (849, "1.6", Motorizacion.Nafta),
                    (850, "1.8", Motorizacion.Nafta),
                    (851, "1.6", Motorizacion.Diesel)),
                Grupo(323, "Suran",
                    (852, "1.6", Motorizacion.Nafta)),
                Grupo(324, "T-Cross",
                    (853, "1.0T", Motorizacion.Nafta),
                    (854, "1.6", Motorizacion.Nafta)),
                Grupo(325, "Taos",
                    (855, "1.4T", Motorizacion.Nafta)),
                Grupo(326, "Tera",
                    (856, "1.0T", Motorizacion.Nafta),
                    (857, "1.6", Motorizacion.Nafta)),
                Grupo(327, "The Beetle",
                    (858, "1.4T", Motorizacion.Nafta),
                    (859, "2.0T", Motorizacion.Nafta)),
                Grupo(328, "Tiguan",
                    (860, "1.4T", Motorizacion.Nafta),
                    (861, "2.0T", Motorizacion.Nafta)),
                Grupo(329, "Vento",
                    (862, "1.4T", Motorizacion.Nafta),
                    (863, "2.0", Motorizacion.Nafta),
                    (864, "2.0T", Motorizacion.Nafta),
                    (865, "2.5", Motorizacion.Nafta),
                    (866, "1.9", Motorizacion.Diesel),
                    (867, "2.0", Motorizacion.Diesel)),
                Grupo(330, "Virtus",
                    (868, "1.0T", Motorizacion.Nafta),
                    (869, "1.6", Motorizacion.Nafta)),
                Grupo(331, "Voyage",
                    (870, "1.6", Motorizacion.Nafta))
            ];
        }
    }
}
