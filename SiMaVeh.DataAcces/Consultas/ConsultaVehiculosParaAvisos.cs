using Microsoft.EntityFrameworkCore;
using SiMaVeh.DataAccess.Consultas.Interfaces;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Consultas
{
    /// <summary>
    /// Carga los vehiculos para el calculo de proximos mantenimientos con Include explicitos (evita el N+1 del lazy loading)
    /// y en consultas separadas (evita la explosion cartesiana de tantas colecciones).
    /// </summary>
    /// <remarks>
    /// Los filtros globales de propiedad del contexto aplican igual que en el resto de las consultas: un Usuario solo
    /// obtiene sus vehiculos, y un vehiculo ajeno no se encuentra.
    /// </remarks>
    /// <param name="context"></param>
    public class ConsultaVehiculosParaAvisos(SiMaVehContext context) : IConsultaVehiculosParaAvisos
    {
        private readonly SiMaVehContext context = context;

        /// <inheritdoc/>
        public async Task<IReadOnlyList<Vehiculo>> ObtenerAsync(long? vehiculoId = null)
        {
            IQueryable<Vehiculo> vehiculos = context.Vehiculos;
            if (vehiculoId.HasValue)
            {
                vehiculos = vehiculos.Where(v => v.Id == vehiculoId.Value);
            }

            return await vehiculos
                .Include(v => v.ModeloVehiculo).ThenInclude(m => m.RepuestosRecomendados).ThenInclude(r => r.PeriodicidadesMantenimiento)
                .Include(v => v.ModeloVehiculo).ThenInclude(m => m.RepuestosRecomendados).ThenInclude(r => r.TargetMantenimiento)
                .Include(v => v.ServiciosReparadores).ThenInclude(s => s.Mantenimientos).ThenInclude(m => m.Recambio)
                    .ThenInclude(r => (r as Repuesto).PeriodicidadesMantenimiento)
                .Include(v => v.ServiciosReparadores).ThenInclude(s => s.Mantenimientos).ThenInclude(m => m.Recambio)
                    .ThenInclude(r => (r as Repuesto).TargetMantenimiento)
                .Include(v => v.ServiciosReparadores).ThenInclude(s => s.Mantenimientos).ThenInclude(m => m.Recambio)
                    .ThenInclude(r => (r as Kit).Repuestos).ThenInclude(r => r.PeriodicidadesMantenimiento)
                .Include(v => v.ServiciosReparadores).ThenInclude(s => s.Mantenimientos).ThenInclude(m => m.Recambio)
                    .ThenInclude(r => (r as Kit).Repuestos).ThenInclude(r => r.TargetMantenimiento)
                .AsSplitQuery()
                .OrderBy(v => v.Id)
                .ToListAsync();
        }
    }
}
