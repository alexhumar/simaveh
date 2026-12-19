using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces
{
    /// <summary>
    /// Interfaz de FixtureGrupoModelo
    /// </summary>
    public interface IFixtureGrupoModelo
    {
        /// <summary>
        /// Get Grupos Modelo
        /// </summary>
        /// <returns></returns>
        IEnumerable<DatosGrupoModelo> GetGruposModelo();
    }
}
