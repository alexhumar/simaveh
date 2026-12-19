using SiMaVeh.Domain.DataSeed.Fixtures.Neumatico.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de neumatico
    /// </summary>
    /// <param name="fixtureNeumatico"></param>
    public class NeumaticoSeeder(IFixtureNeumatico fixtureNeumatico) : SeederBase<Neumatico>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureNeumatico.GetNeumaticos().Select(neumatico => new
            {
                neumatico.Id,
                MarcaId = neumatico.Marca.Id,
                neumatico.Modelo,
                neumatico.Tipo,
                neumatico.ConstruccionCarcasa,
                RelacionAnchoAlto = (int?)neumatico.RelacionAnchoAlto,
                neumatico.DiametroLLanta,
                neumatico.AnchuraSeccionalNominal,
                neumatico.IndiceCarga,
                neumatico.IndiceVelocidad
            });
        }
    }
}
