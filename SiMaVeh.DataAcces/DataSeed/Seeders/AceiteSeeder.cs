using SiMaVeh.Domain.DataSeed.Fixtures.Aceite.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de aceite
    /// </summary>
    /// <param name="fixtureAceite"></param>
    public class AceiteSeeder(IFixtureAceite fixtureAceite) : SeederBase<Aceite>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureAceite.GetAceites().Select(aceite => new
            {
                aceite.Id,
                aceite.Nombre,
                aceite.Descripcion,
                aceite.ViscosidadSAEBajaTemperatura,
                aceite.ViscosidadSAEAltaTemperatura
            });
        }
    }
}
