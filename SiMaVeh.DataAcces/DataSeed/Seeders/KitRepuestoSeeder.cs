using SiMaVeh.DataAccess.Model.Relations;
using SiMaVeh.Domain.DataSeed.Fixtures.Kit.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de relacion kit - repuesto
    /// </summary>
    /// <param name="fixtureKit"></param>
    public class KitRepuestoSeeder(IFixtureKit fixtureKit) : SeederBase<KitRepuesto>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureKit.GetKits().SelectMany(kit => kit.Repuestos.Select(repuesto => new
            {
                KitId = kit.Id,
                RepuestoId = repuesto.Id
            }));
        }
    }
}
