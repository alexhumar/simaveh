using SiMaVeh.Domain.Enums;
using System;
using System.Text.Json.Serialization;

namespace SiMaVeh.Api.Avisos.Dtos
{
    /// <summary>
    /// Proximo mantenimiento de un repuesto de un vehiculo.
    /// </summary>
    /// <param name="VehiculoId">Id del vehiculo (Automoviles).</param>
    /// <param name="Vehiculo">Patente del vehiculo.</param>
    /// <param name="RepuestoId">Id del repuesto.</param>
    /// <param name="Repuesto">Codigo identificador del repuesto.</param>
    /// <param name="TargetMantenimiento">Nombre de lo que se mantiene (pieza, aceite o fluido), si esta asignado.</param>
    /// <param name="Estado">Vencido, Proximo o AlDia.</param>
    /// <param name="KilometrajeActual">Mayor kilometraje conocido del vehiculo.</param>
    /// <param name="SinHistorial">El repuesto nunca se reemplazo: se cuenta desde 0 km y el 1/1 del anio de fabricacion.</param>
    /// <param name="KilometrajeUltimoReemplazo">Kilometraje del ultimo reemplazo, si lo hubo.</param>
    /// <param name="FechaUltimoReemplazo">Fecha del ultimo reemplazo, si lo hubo.</param>
    /// <param name="KilometrajeVencimiento">Kilometraje en que vence, si la periodicidad tiene kilometros.</param>
    /// <param name="FechaVencimiento">Fecha en que vence, si la periodicidad tiene plazo de tiempo.</param>
    /// <param name="KilometrosRestantes">Kilometros que faltan (negativos si ya vencio).</param>
    /// <param name="DiasRestantes">Dias que faltan (negativos si ya vencio).</param>
    public record ProximoMantenimientoDto(
        long VehiculoId,
        string Vehiculo,
        long RepuestoId,
        string Repuesto,
        string TargetMantenimiento,
        [property: JsonConverter(typeof(JsonStringEnumConverter<EstadoProximoMantenimiento>))] EstadoProximoMantenimiento Estado,
        decimal KilometrajeActual,
        bool SinHistorial,
        decimal? KilometrajeUltimoReemplazo,
        DateOnly? FechaUltimoReemplazo,
        decimal? KilometrajeVencimiento,
        DateOnly? FechaVencimiento,
        decimal? KilometrosRestantes,
        int? DiasRestantes);
}
