using SiMaVeh.Domain.DataSeed.Fixtures.Kit.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de kit
    /// </summary>
    /// <param name="fixtureKit"></param>
    public class KitSeeder(IFixtureKit fixtureKit) : SeederBase<Kit>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureKit.GetKits().Select(kit => new
            {
                kit.Id,
                kit.Nombre,
                kit.Descripcion,
                MarcaId = kit.Marca.Id
            });
        }
    }
}
