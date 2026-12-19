using SiMaVeh.Domain.DataSeed.Fixtures.EntidadReparadora.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de entidad reparadora
    /// </summary>
    /// <param name="fixtureEntidadReparadora"></param>
    public class EntidadReparadoraSeeder(IFixtureEntidadReparadora fixtureEntidadReparadora) : SeederBase<EntidadReparadora>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureEntidadReparadora.GetEntidadesReparadoras().Select(entidad => new
            {
                entidad.Id,
                entidad.Nombre,
                TipoEntidadReparadoraId = entidad.TipoEntidadReparadora.Id
            });
        }
    }
}
