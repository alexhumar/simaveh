using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Mitsubishi
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloMitsubishiFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Mitsubishi)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(210, "Eclipse Cross",
                    (539, "1.5T", Motorizacion.Nafta)),
                Grupo(211, "L200",
                    (540, "2.4", Motorizacion.Diesel),
                    (541, "2.5", Motorizacion.Diesel),
                    (542, "3.2", Motorizacion.Diesel)),
                Grupo(212, "Lancer",
                    (543, "1.5", Motorizacion.Nafta),
                    (544, "1.6", Motorizacion.Nafta),
                    (545, "2.0", Motorizacion.Nafta)),
                Grupo(213, "Montero",
                    (546, "3.0", Motorizacion.Nafta),
                    (547, "3.5", Motorizacion.Nafta),
                    (548, "2.5", Motorizacion.Diesel),
                    (549, "2.8", Motorizacion.Diesel),
                    (550, "3.2", Motorizacion.Diesel))
            ];
        }
    }
}
