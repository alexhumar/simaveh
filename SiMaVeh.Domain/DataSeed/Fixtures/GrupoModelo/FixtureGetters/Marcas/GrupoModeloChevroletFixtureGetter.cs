using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Chevrolet
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloChevroletFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Chevrolet)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(38, "Agile",
                    (82, "1.4", Motorizacion.Nafta)),
                Grupo(39, "Astra",
                    (83, "1.8", Motorizacion.Nafta),
                    (84, "2.0", Motorizacion.Nafta),
                    (85, "2.0", Motorizacion.Diesel)),
                Grupo(40, "Aveo",
                    (86, "1.6", Motorizacion.Nafta)),
                Grupo(41, "Blazer",
                    (87, "2.2", Motorizacion.Nafta),
                    (88, "4.3", Motorizacion.Nafta),
                    (89, "2.5", Motorizacion.Diesel),
                    (90, "2.8", Motorizacion.Diesel)),
                Grupo(42, "Captiva",
                    (91, "2.4", Motorizacion.Nafta),
                    (92, "2.0", Motorizacion.Diesel),
                    (93, "1.5", Motorizacion.HibridoEnchufable)),
                Grupo(43, "Celta",
                    (94, "1.4", Motorizacion.Nafta)),
                Grupo(44, "Chevy",
                    (95, "3.8", Motorizacion.Nafta),
                    (96, "4.1", Motorizacion.Nafta)),
                Grupo(45, "Classic",
                    (97, "1.4", Motorizacion.Nafta),
                    (98, "1.6", Motorizacion.Nafta)),
                Grupo(46, "Cobalt",
                    (99, "1.8", Motorizacion.Nafta)),
                Grupo(47, "Corsa",
                    (100, "1.4", Motorizacion.Nafta),
                    (101, "1.6", Motorizacion.Nafta),
                    (102, "1.8", Motorizacion.Nafta),
                    (103, "1.7", Motorizacion.Diesel)),
                Grupo(48, "Corsa Classic",
                    (104, "1.4", Motorizacion.Nafta),
                    (105, "1.6", Motorizacion.Nafta),
                    (106, "1.7", Motorizacion.Diesel)),
                Grupo(49, "Cruze",
                    (107, "1.4T", Motorizacion.Nafta),
                    (108, "1.8", Motorizacion.Nafta),
                    (109, "2.0", Motorizacion.Diesel)),
                Grupo(50, "Equinox",
                    (110, "1.5T", Motorizacion.Nafta)),
                Grupo(51, "Meriva",
                    (111, "1.8", Motorizacion.Nafta),
                    (112, "1.7", Motorizacion.Diesel)),
                Grupo(52, "Montana",
                    (113, "1.2T", Motorizacion.Nafta),
                    (114, "1.8", Motorizacion.Nafta)),
                Grupo(53, "Onix",
                    (115, "1.0T", Motorizacion.Nafta),
                    (116, "1.2", Motorizacion.Nafta),
                    (117, "1.4", Motorizacion.Nafta)),
                Grupo(54, "Onix Plus",
                    (118, "1.0T", Motorizacion.Nafta),
                    (119, "1.2", Motorizacion.Nafta),
                    (120, "1.4", Motorizacion.Nafta)),
                Grupo(55, "Prisma",
                    (121, "1.4", Motorizacion.Nafta)),
                Grupo(56, "S10",
                    (122, "2.4", Motorizacion.Nafta),
                    (123, "2.5", Motorizacion.Diesel),
                    (124, "2.8", Motorizacion.Diesel)),
                Grupo(57, "Silverado",
                    (125, "4.1", Motorizacion.Nafta),
                    (126, "5.3", Motorizacion.Nafta),
                    (127, "6.2", Motorizacion.Nafta),
                    (128, "4.2", Motorizacion.Diesel)),
                Grupo(58, "Sonic",
                    (129, "1.0T", Motorizacion.Nafta),
                    (130, "1.6", Motorizacion.Nafta)),
                Grupo(59, "Spark",
                    (131, "1.0", Motorizacion.Nafta),
                    (132, "1.2", Motorizacion.Nafta)),
                Grupo(60, "Spark EUV",
                    (133, SinCilindrada, Motorizacion.Electrico)),
                Grupo(61, "Spin",
                    (134, "1.8", Motorizacion.Nafta),
                    (135, "1.3", Motorizacion.Diesel)),
                Grupo(62, "Tracker",
                    (136, "1.2T", Motorizacion.Nafta),
                    (137, "1.8", Motorizacion.Nafta)),
                Grupo(63, "Trailblazer",
                    (138, "2.8", Motorizacion.Diesel)),
                Grupo(64, "Vectra",
                    (139, "2.0", Motorizacion.Nafta),
                    (140, "2.2", Motorizacion.Nafta),
                    (141, "2.4", Motorizacion.Nafta),
                    (142, "2.0", Motorizacion.Diesel)),
                Grupo(65, "Zafira",
                    (143, "2.0", Motorizacion.Nafta),
                    (144, "2.0", Motorizacion.Diesel)),
                Grupo(66, "Captiva EV",
                    (145, SinCilindrada, Motorizacion.Electrico))
            ];
        }
    }
}
