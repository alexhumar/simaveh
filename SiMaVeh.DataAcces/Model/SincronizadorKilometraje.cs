using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.Domain.Models;
using System.Linq;

namespace SiMaVeh.DataAccess.Model
{
    /// <summary>
    /// Lleva al vehiculo el kilometraje de sus servicios reparadores. Lo invoca <see cref="SiMaVehContext"/> en cada guardado,
    /// asi cubre todas las formas de escribir un servicio: alta suelta o desde el automovil, PUT, PATCH y el $ref de Vehiculo.
    /// El vehiculo se guarda en la misma transaccion que el servicio.
    /// </summary>
    public class SincronizadorKilometraje : ISincronizadorKilometraje
    {
        /// <inheritdoc/>
        public void Sincronizar(ChangeTracker changeTracker)
        {
            //Los proxies de lazy loading no notifican cambios: hay que detectarlos para ver las altas, ediciones y $ref.
            changeTracker.DetectChanges();

            var servicios = changeTracker.Entries<ServicioReparador>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified)
                .Select(e => e.Entity)
                .ToList();

            foreach (var servicio in servicios)
            {
                servicio.Vehiculo?.RegistrarKilometraje(servicio.KilometrajeVehiculo);
            }
        }
    }
}
