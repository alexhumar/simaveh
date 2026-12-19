using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca BYD
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloBYDFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.BYD)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(17, "Atto 2",
                    (53, "1.5", Motorizacion.HibridoEnchufable)),
                Grupo(18, "Dolphin",
                    (54, SinCilindrada, Motorizacion.Electrico)),
                Grupo(19, "Dolphin Mini",
                    (55, SinCilindrada, Motorizacion.Electrico)),
                Grupo(20, "BYD Seal",
                    (56, SinCilindrada, Motorizacion.Electrico)),
                Grupo(21, "Seal U",
                    (57, "1.5", Motorizacion.HibridoEnchufable)),
                Grupo(22, "Shark",
                    (58, "1.5T", Motorizacion.HibridoEnchufable)),
                Grupo(23, "Song Plus",
                    (59, "1.5", Motorizacion.HibridoEnchufable)),
                Grupo(24, "Song Pro",
                    (60, "1.5", Motorizacion.HibridoEnchufable)),
                Grupo(25, "Yuan Plus",
                    (61, SinCilindrada, Motorizacion.Electrico)),
                Grupo(26, "Yuan Pro",
                    (62, SinCilindrada, Motorizacion.Electrico)),
                Grupo(27, "Seagull",
                    (63, SinCilindrada, Motorizacion.Electrico)),
                Grupo(28, "BYD e2",
                    (64, SinCilindrada, Motorizacion.Electrico)),
                Grupo(29, "BYD D1",
                    (65, SinCilindrada, Motorizacion.Electrico))
            ];
        }
    }
}
