using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Toyota
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloToyotaFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Toyota)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(294, "Corolla",
                    (772, "1.6", Motorizacion.Nafta),
                    (773, "1.8", Motorizacion.Nafta),
                    (774, "2.0", Motorizacion.Nafta),
                    (775, "2.0", Motorizacion.Diesel),
                    (776, "1.8", Motorizacion.Hibrido)),
                Grupo(295, "Corolla Cross",
                    (777, "2.0", Motorizacion.Nafta),
                    (778, "1.8", Motorizacion.Hibrido)),
                Grupo(296, "Etios",
                    (779, "1.5", Motorizacion.Nafta)),
                Grupo(297, "Hiace",
                    (780, "2.8", Motorizacion.Diesel)),
                Grupo(298, "Hilux",
                    (781, "2.7", Motorizacion.Nafta),
                    (782, "2.4", Motorizacion.Diesel),
                    (783, "2.5", Motorizacion.Diesel),
                    (784, "2.8", Motorizacion.Diesel),
                    (785, "3.0", Motorizacion.Diesel)),
                Grupo(299, "Land Cruiser",
                    (786, "4.2", Motorizacion.Diesel),
                    (787, "4.5", Motorizacion.Diesel)),
                Grupo(300, "RAV4",
                    (788, "2.0", Motorizacion.Nafta),
                    (789, "2.4", Motorizacion.Nafta),
                    (790, "2.5", Motorizacion.Nafta),
                    (791, "2.5", Motorizacion.Hibrido),
                    (792, "2.5", Motorizacion.HibridoEnchufable)),
                Grupo(301, "SW4",
                    (793, "2.7", Motorizacion.Nafta),
                    (794, "2.8", Motorizacion.Diesel),
                    (795, "3.0", Motorizacion.Diesel)),
                Grupo(302, "Yaris",
                    (796, "1.5", Motorizacion.Nafta)),
                Grupo(303, "Yaris Cross",
                    (797, "1.5", Motorizacion.Nafta),
                    (798, "1.5", Motorizacion.Hibrido))
            ];
        }
    }
}
