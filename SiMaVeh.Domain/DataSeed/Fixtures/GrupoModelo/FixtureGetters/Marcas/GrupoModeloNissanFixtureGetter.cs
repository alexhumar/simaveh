using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Nissan
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloNissanFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Nissan)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(214, "Frontier",
                    (551, "2.3", Motorizacion.Diesel),
                    (552, "2.5", Motorizacion.Diesel),
                    (553, "2.8", Motorizacion.Diesel)),
                Grupo(215, "Kait",
                    (554, "1.6", Motorizacion.Nafta)),
                Grupo(216, "Kicks",
                    (555, "1.0T", Motorizacion.Nafta),
                    (556, "1.6", Motorizacion.Nafta)),
                Grupo(217, "March",
                    (557, "1.6", Motorizacion.Nafta)),
                Grupo(218, "Note",
                    (558, "1.6", Motorizacion.Nafta)),
                Grupo(219, "NP300",
                    (559, "2.5", Motorizacion.Diesel)),
                Grupo(220, "Pick-up D21",
                    (560, "2.4", Motorizacion.Nafta),
                    (561, "2.7", Motorizacion.Diesel)),
                Grupo(221, "Pick-up D22",
                    (562, "2.7", Motorizacion.Diesel),
                    (563, "3.2", Motorizacion.Diesel)),
                Grupo(222, "Sentra",
                    (564, "1.6", Motorizacion.Nafta),
                    (565, "1.8", Motorizacion.Nafta),
                    (566, "2.0", Motorizacion.Nafta)),
                Grupo(223, "Tiida",
                    (567, "1.8", Motorizacion.Nafta)),
                Grupo(224, "Versa",
                    (568, "1.6", Motorizacion.Nafta)),
                Grupo(225, "X-Trail",
                    (569, "2.0", Motorizacion.Nafta),
                    (570, "2.5", Motorizacion.Nafta),
                    (571, "2.2", Motorizacion.Diesel),
                    (572, "1.5T", Motorizacion.Hibrido))
            ];
        }
    }
}
