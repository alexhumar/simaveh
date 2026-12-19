using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Base;
using SiMaVeh.Domain.DataSeed.Fixtures.Marca.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.FixtureGetters.Marcas
{
    /// <summary>
    /// Fixture getter de grupos de modelos de la marca Honda
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="marcaFixtureGetter"></param>
    public class GrupoModeloHondaFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IMarcaFixtureGetter marcaFixtureGetter) : GrupoModeloFixtureGetter(datosEntidadBuilder, marcaFixtureGetter, Constants.Marcas.Marca.Honda)
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public override ICollection<DatosGrupoModelo> Get()
        {
            return
            [
                Grupo(152, "Accord",
                    (390, "2.0", Motorizacion.Nafta),
                    (391, "2.0T", Motorizacion.Nafta),
                    (392, "2.2", Motorizacion.Nafta),
                    (393, "2.4", Motorizacion.Nafta),
                    (394, "3.0", Motorizacion.Nafta),
                    (395, "3.5", Motorizacion.Nafta),
                    (396, "2.0", Motorizacion.Hibrido)),
                Grupo(153, "City",
                    (397, "1.5", Motorizacion.Nafta)),
                Grupo(154, "Civic",
                    (398, "1.5", Motorizacion.Nafta),
                    (399, "1.5T", Motorizacion.Nafta),
                    (400, "1.6", Motorizacion.Nafta),
                    (401, "1.7", Motorizacion.Nafta),
                    (402, "1.8", Motorizacion.Nafta),
                    (403, "2.0", Motorizacion.Nafta),
                    (404, "2.0", Motorizacion.Hibrido)),
                Grupo(155, "CR-V",
                    (405, "1.5T", Motorizacion.Nafta),
                    (406, "2.0", Motorizacion.Nafta),
                    (407, "2.4", Motorizacion.Nafta),
                    (408, "2.0", Motorizacion.Hibrido)),
                Grupo(156, "Fit",
                    (409, "1.4", Motorizacion.Nafta),
                    (410, "1.5", Motorizacion.Nafta)),
                Grupo(157, "HR-V",
                    (411, "1.5", Motorizacion.Nafta),
                    (412, "1.5T", Motorizacion.Nafta),
                    (413, "1.8", Motorizacion.Nafta)),
                Grupo(158, "WR-V",
                    (414, "1.5", Motorizacion.Nafta)),
                Grupo(159, "ZR-V",
                    (415, "2.0", Motorizacion.Nafta))
            ];
        }
    }
}
