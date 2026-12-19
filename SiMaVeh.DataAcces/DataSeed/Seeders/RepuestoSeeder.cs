using SiMaVeh.Domain.DataSeed.Fixtures.Repuesto.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de repuesto
    /// </summary>
    /// <param name="fixtureRepuesto"></param>
    public class RepuestoSeeder(IFixtureRepuesto fixtureRepuesto) : SeederBase<Repuesto>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureRepuesto.GetRepuestos().Select(repuesto => new
            {
                repuesto.Id,
                repuesto.CodigoIdentificador,
                MarcaId = repuesto.Marca.Id,
                TargetMantenimientoId = repuesto.TargetMantenimiento.Id
            });
        }
    }
}
