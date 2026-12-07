using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Consultas.Interfaces
{
    /// <summary>
    /// Carga los vehiculos con todo lo que necesita el calculo de proximos mantenimientos.
    /// </summary>
    public interface IConsultaVehiculosParaAvisos
    {
        /// <summary>
        /// Vehiculos visibles para la cuenta actual (filtros de propiedad), o solo el indicado, ordenados por Id. Cada uno trae
        /// su modelo con los repuestos recomendados, y sus servicios con los mantenimientos y los recambios (los kits con sus
        /// repuestos), con las periodicidades y el target de cada repuesto.
        /// </summary>
        /// <param name="vehiculoId">Id del vehiculo, o null para todos.</param>
        /// <returns></returns>
        Task<IReadOnlyList<Vehiculo>> ObtenerAsync(long? vehiculoId = null);
    }
}
