using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Suzuki
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloSuzukiFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Suzuki)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(285, "Alto",
                    (748, "0.8", Motorizacion.Nafta),
                    (749, "1.0", Motorizacion.Nafta)),
                Grupo(286, "Celerio",
                    (750, "1.0", Motorizacion.Nafta)),
                Grupo(287, "Dzire",
                    (751, "1.2", Motorizacion.Nafta),
                    (752, "1.2", Motorizacion.Hibrido)),
                Grupo(288, "Fronx",
                    (753, "1.5", Motorizacion.Hibrido)),
                Grupo(289, "Fun",
                    (754, "1.0", Motorizacion.Nafta),
                    (755, "1.4", Motorizacion.Nafta)),
                Grupo(290, "Grand Vitara",
                    (756, "1.6", Motorizacion.Nafta),
                    (757, "2.0", Motorizacion.Nafta),
                    (758, "2.4", Motorizacion.Nafta),
                    (759, "2.0", Motorizacion.Diesel),
                    (760, "1.5", Motorizacion.Hibrido)),
                Grupo(291, "Jimny",
                    (761, "1.3", Motorizacion.Nafta),
                    (762, "1.5", Motorizacion.Nafta)),
                Grupo(292, "Swift",
                    (763, "1.2", Motorizacion.Nafta),
                    (764, "1.3", Motorizacion.Nafta),
                    (765, "1.4", Motorizacion.Nafta),
                    (766, "1.4T", Motorizacion.Nafta),
                    (767, "1.5", Motorizacion.Nafta),
                    (768, "1.2", Motorizacion.Hibrido)),
                Grupo(293, "Vitara",
                    (769, "1.4T", Motorizacion.Nafta),
                    (770, "1.6", Motorizacion.Nafta),
                    (771, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
