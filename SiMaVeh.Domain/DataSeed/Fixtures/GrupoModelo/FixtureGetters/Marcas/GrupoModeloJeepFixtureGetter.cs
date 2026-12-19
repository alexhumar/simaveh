using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Jeep
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloJeepFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Jeep)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(173, "Avenger",
                    (447, "1.0T", Motorizacion.Hibrido)),
                Grupo(174, "Cherokee",
                    (448, "2.4", Motorizacion.Nafta),
                    (449, "3.7", Motorizacion.Nafta),
                    (450, "4.0", Motorizacion.Nafta),
                    (451, "2.5", Motorizacion.Diesel)),
                Grupo(175, "Commander",
                    (452, "1.3T", Motorizacion.Nafta),
                    (453, "2.0T", Motorizacion.Nafta),
                    (454, "2.0", Motorizacion.Diesel)),
                Grupo(176, "Compass",
                    (455, "1.3T", Motorizacion.Nafta),
                    (456, "2.0", Motorizacion.Nafta),
                    (457, "2.0T", Motorizacion.Nafta),
                    (458, "2.4", Motorizacion.Nafta),
                    (459, "2.0", Motorizacion.Diesel)),
                Grupo(177, "Grand Cherokee",
                    (460, "3.6", Motorizacion.Nafta),
                    (461, "4.0", Motorizacion.Nafta),
                    (462, "4.7", Motorizacion.Nafta),
                    (463, "5.7", Motorizacion.Nafta),
                    (464, "3.1", Motorizacion.Diesel)),
                Grupo(178, "Patriot",
                    (465, "2.4", Motorizacion.Nafta)),
                Grupo(179, "Renegade",
                    (466, "1.3T", Motorizacion.Nafta),
                    (467, "1.8", Motorizacion.Nafta),
                    (468, "2.4", Motorizacion.Nafta),
                    (469, "2.0", Motorizacion.Diesel))
            ];
        }
    }
}
