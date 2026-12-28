using SiMaVeh.Domain.BusinessLogic.Mantenimientos.Interfaces;
using SiMaVeh.Domain.Enums;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.BusinessLogic.Mantenimientos
{
    /// <summary>
    /// Calcula los proximos mantenimientos de un vehiculo. Reglas (ver specs/02-dominio/mantenimiento.md):
    /// <list type="bullet">
    /// <item>Se controlan los repuestos recomendados para el modelo del vehiculo y los que ya se le reemplazaron
    /// (un kit reemplazado cuenta como reemplazo de cada uno de sus repuestos).</item>
    /// <item>Periodicidad aplicable: la del repuesto para el modelo del vehiculo; si no hay, la default. No puede haber dos
    /// para el mismo modelo ni dos default (VerificadorUnicidad); si quedaron de antes de esa regla, se usa la de menor Id.
    /// Un repuesto sin periodicidad aplicable no se informa.</item>
    /// <item>Se cuenta desde el ultimo reemplazo (kilometraje y fecha de fin de su servicio) o, si nunca se reemplazo,
    /// desde 0 km y el 1/1 del anio de fabricacion.</item>
    /// <item>Vence por kilometros o por tiempo, lo que ocurra primero.</item>
    /// </list>
    /// </summary>
    public class CalculadoraProximosMantenimientos : ICalculadoraProximosMantenimientos
    {
        /// <inheritdoc/>
        public IReadOnlyList<ProximoMantenimiento> Calcular(Vehiculo vehiculo, DateTime hoy, UmbralesAviso umbrales)
        {
            ArgumentNullException.ThrowIfNull(vehiculo);
            ArgumentNullException.ThrowIfNull(umbrales);

            var fecha = hoy.Date;
            var kilometrajeActual = KilometrajeActual(vehiculo);
            var ultimosReemplazos = UltimosReemplazos(vehiculo);
            var recomendados = vehiculo.ModeloVehiculo?.RepuestosRecomendados ?? Enumerable.Empty<Repuesto>();

            return recomendados
                .Concat(ultimosReemplazos.Keys)
                .Distinct()
                .OrderBy(r => r.Id)
                .Select(repuesto => Calcular(vehiculo, repuesto, ultimosReemplazos.GetValueOrDefault(repuesto), kilometrajeActual, fecha, umbrales))
                .Where(p => p != null)
                .ToList();
        }

        private static ProximoMantenimiento Calcular(Vehiculo vehiculo, Repuesto repuesto, ServicioReparador ultimoReemplazo,
            decimal kilometrajeActual, DateTime hoy, UmbralesAviso umbrales)
        {
            var periodicidad = PeriodicidadAplicable(repuesto, vehiculo.ModeloVehiculo);
            if (periodicidad == null)
            {
                return null;
            }

            var kilometrajeBase = ultimoReemplazo?.KilometrajeVehiculo ?? 0;
            var fechaBase = ultimoReemplazo?.FechaFin.Date ?? InicioAnioFabricacion(vehiculo);

            decimal? kilometrajeVencimiento = periodicidad.Kilometros.HasValue ? kilometrajeBase + periodicidad.Kilometros.Value : null;
            DateTime? fechaVencimiento = TienePlazoTiempo(periodicidad)
                ? fechaBase.AddYears(periodicidad.Anios ?? 0).AddMonths(periodicidad.Meses ?? 0).AddDays(periodicidad.Dias ?? 0)
                : null;

            var kilometrosRestantes = kilometrajeVencimiento - kilometrajeActual;
            int? diasRestantes = fechaVencimiento.HasValue ? (fechaVencimiento.Value - hoy).Days : null;

            return new ProximoMantenimiento(vehiculo, repuesto, periodicidad, kilometrajeActual, ultimoReemplazo, kilometrajeBase, fechaBase,
                kilometrajeVencimiento, fechaVencimiento, kilometrosRestantes, diasRestantes, Estado(kilometrosRestantes, diasRestantes, umbrales));
        }

        private static EstadoProximoMantenimiento Estado(decimal? kilometrosRestantes, int? diasRestantes, UmbralesAviso umbrales)
        {
            if (kilometrosRestantes <= 0 || diasRestantes <= 0)
            {
                return EstadoProximoMantenimiento.Vencido;
            }

            if (kilometrosRestantes <= umbrales.Kilometros || diasRestantes <= umbrales.Dias)
            {
                return EstadoProximoMantenimiento.Proximo;
            }

            return EstadoProximoMantenimiento.AlDia;
        }

        /// <summary>
        /// El mayor kilometraje conocido: el del vehiculo o el de alguno de sus servicios.
        /// </summary>
        private static decimal KilometrajeActual(Vehiculo vehiculo) =>
            vehiculo.ServiciosReparadores
                .Select(s => s.KilometrajeVehiculo)
                .Append(vehiculo.Kilometraje)
                .Max();

        /// <summary>
        /// Para cada repuesto reemplazado en el vehiculo (directamente o dentro de un kit), el servicio del ultimo reemplazo.
        /// </summary>
        private static Dictionary<Repuesto, ServicioReparador> UltimosReemplazos(Vehiculo vehiculo) =>
            vehiculo.ServiciosReparadores
                .SelectMany(servicio => servicio.Mantenimientos
                    .Where(m => m.Accion == AccionMantenimiento.Reemplazo)
                    .SelectMany(m => RepuestosDe(m.Recambio))
                    .Select(repuesto => (Repuesto: repuesto, Servicio: servicio)))
                .GroupBy(r => r.Repuesto)
                .ToDictionary(g => g.Key, g => g
                    .Select(r => r.Servicio)
                    .OrderByDescending(s => s.FechaFin)
                    .ThenByDescending(s => s.KilometrajeVehiculo)
                    .ThenByDescending(s => s.Id)
                    .First());

        private static IEnumerable<Repuesto> RepuestosDe(Recambio recambio) => recambio switch
        {
            Repuesto repuesto => [repuesto],
            Kit kit => kit.Repuestos,
            _ => []
        };

        private static PeriodicidadMantenimiento PeriodicidadAplicable(Repuesto repuesto, ModeloVehiculo modelo)
        {
            var conPlazos = repuesto.PeriodicidadesMantenimiento
                .Where(p => p.Kilometros.HasValue || TienePlazoTiempo(p))
                .OrderBy(p => p.Id)
                .ToList();

            return (modelo == null ? null : conPlazos.FirstOrDefault(p => Equals(p.ModeloVehiculo, modelo)))
                ?? conPlazos.FirstOrDefault(p => p.EsDefault);
        }

        private static bool TienePlazoTiempo(PeriodicidadMantenimiento periodicidad) =>
            periodicidad.Dias.HasValue || periodicidad.Meses.HasValue || periodicidad.Anios.HasValue;

        private static DateTime InicioAnioFabricacion(Vehiculo vehiculo) =>
            new(Math.Clamp(vehiculo.AnioFabricacion, DateTime.MinValue.Year, DateTime.MaxValue.Year), 1, 1);
    }
}
