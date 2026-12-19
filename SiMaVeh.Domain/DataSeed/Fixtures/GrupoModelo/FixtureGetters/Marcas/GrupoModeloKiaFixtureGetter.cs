using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Kia
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloKiaFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Kia)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(185, "Carnival",
                    (476, "2.2", Motorizacion.Diesel),
                    (477, "2.9", Motorizacion.Diesel)),
                Grupo(186, "K2500",
                    (478, "2.5", Motorizacion.Diesel)),
                Grupo(187, "K3",
                    (479, "1.6", Motorizacion.Nafta)),
                Grupo(188, "K3 Cross",
                    (480, "1.6", Motorizacion.Nafta)),
                Grupo(189, "Niro",
                    (481, "1.6", Motorizacion.Hibrido)),
                Grupo(190, "Sorento",
                    (482, "2.4", Motorizacion.Nafta),
                    (483, "3.5", Motorizacion.Nafta),
                    (484, "2.2", Motorizacion.Diesel),
                    (485, "2.5", Motorizacion.Diesel)),
                Grupo(191, "Sportage",
                    (486, "1.6T", Motorizacion.Nafta),
                    (487, "2.0", Motorizacion.Nafta),
                    (488, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
