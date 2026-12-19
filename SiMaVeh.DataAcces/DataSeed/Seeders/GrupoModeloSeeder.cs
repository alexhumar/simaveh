using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de grupo modelo
    /// </summary>
    /// <param name="fixtureGrupoModelo"></param>
    public class GrupoModeloSeeder(IFixtureGrupoModelo fixtureGrupoModelo) : SeederBase<GrupoModelo>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureGrupoModelo.GetGruposModelo().Select(grupo => new
            {
                grupo.Id,
                grupo.Nombre,
                MarcaId = grupo.Marca.Id
            });
        }
    }
}
