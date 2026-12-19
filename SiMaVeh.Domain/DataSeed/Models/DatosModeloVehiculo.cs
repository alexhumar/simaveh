namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de modelos de vehiculo: una version por motorizacion
    /// </summary>
    public class DatosModeloVehiculo
    {
        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Version
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Motorizacion: determina las recomendaciones. Es un dato interno del seed, no del dominio
        /// </summary>
        public Motorizacion Motorizacion { get; set; }
    }
}
