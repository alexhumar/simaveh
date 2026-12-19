using SiMaVeh.DataAccess.Model.Relations;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.DataSeed.Recomendaciones.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de relacion modelo vehiculo - fuente de energia recomendada
    /// </summary>
    /// <param name="fixtureGrupoModelo"></param>
    /// <param name="recomendadorMotorizacion"></param>
    public class ModeloVehiculoFuenteEnergiaSeeder(IFixtureGrupoModelo fixtureGrupoModelo,
        IRecomendadorMotorizacion recomendadorMotorizacion) : SeederBase<ModeloVehiculoFuenteEnergia>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureGrupoModelo.GetGruposModelo()
                .SelectMany(grupo => grupo.Modelos)
                .SelectMany(modelo => recomendadorMotorizacion.GetFuentesEnergia(modelo.Motorizacion).Select(fuenteEnergia => new
                {
                    ModeloVehiculoId = modelo.Id,
                    FuenteEnergiaId = fuenteEnergia.Id
                }));
        }
    }
}
