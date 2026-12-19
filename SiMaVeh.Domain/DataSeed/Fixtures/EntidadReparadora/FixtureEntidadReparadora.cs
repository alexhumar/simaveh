using SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.Interfaces;
using SiMaVeh.Domain.DataSeed.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora
{
    /// <summary>
    /// Fixture con informacion de entidades reparadoras
    /// </summary>
    /// <param name="entidadReparadoraFixtureGettersProvider"></param>
    public class FixtureEntidadReparadora(IEntidadReparadoraFixtureGettersProvider entidadReparadoraFixtureGettersProvider) : IFixtureEntidadReparadora
    {
        private readonly DatosEntidadReparadora[] datos =
        [
            .. entidadReparadoraFixtureGettersProvider.GetFixtureGetters().SelectMany(g => g.Get())
        ];

        /// <summary>
        /// Get Entidades Reparadoras
        /// </summary>
        /// <returns></returns>
        public IEnumerable<DatosEntidadReparadora> GetEntidadesReparadoras()
        {
            return datos;
        }
    }
}
