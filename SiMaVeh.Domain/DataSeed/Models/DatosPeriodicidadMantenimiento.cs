namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de periodicidades de mantenimiento default
    /// </summary>
    public class DatosPeriodicidadMantenimiento
    {
        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Repuesto
        /// </summary>
        public DatosRepuesto Repuesto { get; set; }

        /// <summary>
        /// Kilometros
        /// </summary>
        public long? Kilometros { get; set; }

        /// <summary>
        /// Años
        /// </summary>
        public int? Anios { get; set; }
    }
}
