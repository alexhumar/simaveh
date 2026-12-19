namespace SiMaVeh.Domain.DataSeed.Models
{
    /// <summary>
    /// Datos de piezas
    /// </summary>
    public class DatosPieza : DatosEntidadBase<long>
    {
        /// <summary>
        /// Ubicacion (null si no aplica)
        /// </summary>
        public DatosUbicacionPieza UbicacionPieza { get; set; }
    }
}
