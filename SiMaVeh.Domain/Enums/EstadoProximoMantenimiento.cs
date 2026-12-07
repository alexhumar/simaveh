namespace SiMaVeh.Domain.Enums
{
    /// <summary>
    /// Estado del proximo mantenimiento de un repuesto de un vehiculo. El orden de los valores es el de urgencia.
    /// </summary>
    public enum EstadoProximoMantenimiento
    {
        /// <summary>
        /// Se alcanzo el kilometraje o la fecha de vencimiento.
        /// </summary>
        Vencido,
        /// <summary>
        /// Falta poco para el vencimiento (segun los umbrales de anticipacion).
        /// </summary>
        Proximo,
        /// <summary>
        /// Todavia falta para el vencimiento.
        /// </summary>
        AlDia
    }
}
