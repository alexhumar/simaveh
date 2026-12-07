using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;

namespace SiMaVeh.Domain.BusinessLogic.Mantenimientos.Interfaces
{
    /// <summary>
    /// Calcula los proximos mantenimientos de un vehiculo a partir de su kilometraje, los reemplazos hechos en sus servicios
    /// y la periodicidad de cada repuesto.
    /// </summary>
    public interface ICalculadoraProximosMantenimientos
    {
        /// <summary>
        /// Calcula un proximo mantenimiento por cada repuesto controlado del vehiculo que tenga una periodicidad aplicable.
        /// </summary>
        /// <param name="vehiculo">Vehiculo con su modelo, sus servicios, mantenimientos y repuestos ya cargados.</param>
        /// <param name="hoy">Fecha de referencia (se usa solo la parte de fecha).</param>
        /// <param name="umbrales">Anticipacion para el estado Proximo.</param>
        /// <returns></returns>
        IReadOnlyList<ProximoMantenimiento> Calcular(Vehiculo vehiculo, DateTime hoy, UmbralesAviso umbrales);
    }
}
