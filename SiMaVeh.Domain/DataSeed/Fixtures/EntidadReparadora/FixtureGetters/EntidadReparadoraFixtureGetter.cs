using SiMaVeh.Domain.DataSeed.Fixtures.Builders.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.Interfaces;
using SiMaVeh.Domain.DataSeed.Fixtures.TipoEntidadReparadora.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.FixtureGetters
{
    /// <summary>
    /// Fixture getter de entidades reparadoras
    /// </summary>
    /// <param name="datosEntidadBuilder"></param>
    /// <param name="fixtureTipoEntidadReparadora"></param>
    public class EntidadReparadoraFixtureGetter(IDatosEntidadBuilder datosEntidadBuilder,
        IFixtureTipoEntidadReparadora fixtureTipoEntidadReparadora) : IFixtureGetter<DatosEntidadReparadora>
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <returns></returns>
        public ICollection<DatosEntidadReparadora> Get()
        {
            return
            [
                datosEntidadBuilder.BuildEntidadReparadora(1, "Mecánico particular no especificado", GetTipo(Constants.TiposEntidadReparadora.TipoEntidadReparadora.MecanicoParticular)),
                datosEntidadBuilder.BuildEntidadReparadora(2, "Taller no especificado", GetTipo(Constants.TiposEntidadReparadora.TipoEntidadReparadora.TallerMecanico)),
                datosEntidadBuilder.BuildEntidadReparadora(3, "Estación de servicio no especificada", GetTipo(Constants.TiposEntidadReparadora.TipoEntidadReparadora.EstacionDeServicio)),
                datosEntidadBuilder.BuildEntidadReparadora(4, "Lubricentro no especificado", GetTipo(Constants.TiposEntidadReparadora.TipoEntidadReparadora.Lubricentro)),
                datosEntidadBuilder.BuildEntidadReparadora(5, "Hogar (por cuenta propia)", GetTipo(Constants.TiposEntidadReparadora.TipoEntidadReparadora.Hogar))
            ];
        }

        private DatosEntidad GetTipo(string nombre)
        {
            return fixtureTipoEntidadReparadora.GetTiposEntidadReparadora().Single(t => t.Nombre == nombre);
        }
    }
}
