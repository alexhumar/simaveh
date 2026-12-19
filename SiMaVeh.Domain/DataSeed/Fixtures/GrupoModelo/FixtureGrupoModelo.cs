using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo
{
    /// <summary>
    /// Fixture con informacion de grupos de modelos
    /// </summary>
    /// <param name="grupoModeloFixtureGettersProvider"></param>
    public class FixtureGrupoModelo(IGrupoModeloFixtureGettersProvider grupoModeloFixtureGettersProvider) : IFixtureGrupoModelo
    {
        private readonly DatosGrupoModelo[] datos =
        [
            .. grupoModeloFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Grupos Modelo
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosGrupoModelo> GetGruposModelo()
        {
            return datos;
        }
    }
}
