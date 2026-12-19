using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Jetour
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloJetourFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Jetour)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(180, "Jetour T1",
                    (470, "1.5T", Motorizacion.HibridoEnchufable)),
                Grupo(181, "Jetour T2",
                    (471, "2.0T", Motorizacion.Nafta),
                    (472, "1.5T", Motorizacion.HibridoEnchufable)),
                Grupo(182, "Jetour X50",
                    (473, "1.5T", Motorizacion.Nafta)),
                Grupo(183, "Jetour X70",
                    (474, "1.5T", Motorizacion.Nafta))
            ];
        }
    }
}
