using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Models;
using System;

namespace SiMaVeh.Domain.BusinessLogic.Mantenimientos
{
    /// <summary>
    /// Proximo mantenimiento de un repuesto de un vehiculo, calculado por <see cref="Interfaces.ICalculadoraProximosMantenimientos"/>.
    /// </summary>
    /// <param name="Vehiculo">Vehiculo.</param>
    /// <param name="Repuesto">Repuesto que hay que reemplazar.</param>
    /// <param name="Periodicidad">Periodicidad aplicada (la del modelo del vehiculo o la default).</param>
    /// <param name="KilometrajeActual">Mayor kilometraje conocido del vehiculo (el propio o el de sus servicios).</param>
    /// <param name="UltimoReemplazo">Servicio del ultimo reemplazo, o null si nunca se reemplazo.</param>
    /// <param name="KilometrajeBase">Kilometraje desde el que se cuenta: el del ultimo reemplazo, o 0.</param>
    /// <param name="FechaBase">Fecha desde la que se cuenta: la del ultimo reemplazo, o el 1/1 del anio de fabricacion.</param>
    /// <param name="KilometrajeVencimiento">Kilometraje en que vence, o null si la periodicidad no tiene kilometros.</param>
    /// <param name="FechaVencimiento">Fecha en que vence, o null si la periodicidad no tiene plazo de tiempo.</param>
    /// <param name="KilometrosRestantes">Kilometros que faltan (negativos si ya vencio), o null.</param>
    /// <param name="DiasRestantes">Dias que faltan (negativos si ya vencio), o null.</param>
    /// <param name="Estado">Estado segun los vencimientos y los umbrales.</param>
    public record ProximoMantenimiento(
        Vehiculo Vehiculo,
        Repuesto Repuesto,
        PeriodicidadMantenimiento Periodicidad,
        decimal KilometrajeActual,
        ServicioReparador UltimoReemplazo,
        decimal KilometrajeBase,
        DateTime FechaBase,
        decimal? KilometrajeVencimiento,
        DateTime? FechaVencimiento,
        decimal? KilometrosRestantes,
        int? DiasRestantes,
        EstadoProximoMantenimiento Estado)
    {
        /// <summary>
        /// Verdadero si el repuesto nunca se reemplazo en el vehiculo (se cuenta desde 0 km y la fabricacion).
        /// </summary>
        public bool SinHistorial => UltimoReemplazo == null;
    }
}
