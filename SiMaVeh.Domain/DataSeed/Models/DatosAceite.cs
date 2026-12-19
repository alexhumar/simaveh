namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de aceites
    /// </summary>
    public class DatosAceite : DatosEntidadBase<long>
    {
        /// <summary>
        /// Viscosidad SAE a baja temperatura
        /// </summary>
        public int ViscosidadSAEBajaTemperatura { get; set; }

        /// <summary>
        /// Viscosidad SAE a alta temperatura
        /// </summary>
        public int ViscosidadSAEAltaTemperatura { get; set; }
    }
}
