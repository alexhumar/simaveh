using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de kits de repuestos
    /// </summary>
    public class DatosKit : DatosEntidadBase<long>
    {
        /// <summary>
        /// Marca
        /// </summary>
        public DatosMarca Marca { get; set; }

        /// <summary>
        /// Repuestos que lo componen
        /// </summary>
        public IReadOnlyCollection<DatosRepuesto> Repuestos { get; set; }
    }
}
