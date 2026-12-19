using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Leapmotor
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloLeapmotorFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Leapmotor)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(192, "Leapmotor B10",
                    (489, "1.5", Motorizacion.HibridoEnchufable)),
                Grupo(193, "Leapmotor C10",
                    (490, "1.5", Motorizacion.HibridoEnchufable))
            ];
        }
    }
}
