namespace SiMaVeh.Api.Avisos
{
    /// <summary>
    /// Anticipacion de los avisos de proximos mantenimientos (seccion "AvisosMantenimiento"): un mantenimiento pasa a estar
    /// proximo cuando faltan a lo sumo estos kilometros o estos dias.
    /// </summary>
    public class OpcionesAvisosMantenimiento
    {
        /// <summary>
        /// Seccion de configuracion.
        /// </summary>
        public const string Seccion = "AvisosMantenimiento";

        /// <summary>
        /// Kilometros de anticipacion.
        /// </summary>
        public decimal KilometrosAnticipacion { get; set; } = 1000;

        /// <summary>
        /// Dias de anticipacion.
        /// </summary>
        public int DiasAnticipacion { get; set; } = 30;
    }
}
