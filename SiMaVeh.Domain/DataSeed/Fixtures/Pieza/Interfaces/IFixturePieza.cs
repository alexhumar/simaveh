using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces
{
    /// <summary>
    /// Interfaz de FixturePieza
    /// </summary>
    public interface IFixturePieza
    {
        /// <summary>
        /// Get Piezas
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosPieza> GetPiezas();
    }
}
