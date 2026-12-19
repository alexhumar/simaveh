using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de grupos de modelos
    /// </summary>
    public class DatosGrupoModelo : DatosEntidadBase<long>
    {
        /// <summary>
        /// Marca
        /// </summary>
        public DatosMarca Marca { get; set; }

        /// <summary>
        /// Modelos del grupo
        /// </summary>
        public IReadOnlyCollection<DatosModeloVehiculo> Modelos { get; set; }
    }
}
