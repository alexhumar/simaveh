using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Chery
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloCheryFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Chery)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(31, "QQ",
                    (67, "0.8", Motorizacion.Nafta),
                    (68, "1.0", Motorizacion.Nafta),
                    (69, "1.1", Motorizacion.Nafta)),
                Grupo(32, "Tiggo",
                    (70, "1.6", Motorizacion.Nafta),
                    (71, "2.0", Motorizacion.Nafta)),
                Grupo(33, "Tiggo 2",
                    (72, "1.5", Motorizacion.Nafta)),
                Grupo(34, "Tiggo 3",
                    (73, "1.6", Motorizacion.Nafta)),
                Grupo(35, "Tiggo 4",
                    (74, "1.5", Motorizacion.Nafta),
                    (75, "1.5T", Motorizacion.Nafta),
                    (76, "2.0", Motorizacion.Nafta),
                    (77, "1.5", Motorizacion.Hibrido)),
                Grupo(36, "Tiggo 5",
                    (78, "2.0", Motorizacion.Nafta)),
                Grupo(37, "Tiggo 7",
                    (79, "1.5T", Motorizacion.Nafta),
                    (80, "1.5T", Motorizacion.Hibrido),
                    (81, "1.5T", Motorizacion.HibridoEnchufable))
            ];
        }
    }
}
