using SiMaVeh.Domain.DataSeed.Fixtures.Fluido.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de fluido
    /// </summary>
    /// <param name="fixtureFluido"></param>
    public class FluidoSeeder(IFixtureFluido fixtureFluido) : SeederBase<Fluido>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureFluido.GetFluidos().Select(fluido => new
            {
                fluido.Id,
                fluido.Nombre,
                fluido.Descripcion
            });
        }
    }
}
