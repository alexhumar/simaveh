using SiMaVeh.DataAccess.Model.Relations;
using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.DataSeed.Recomendaciones.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de relacion modelo vehiculo - repuesto recomendado
    /// </summary>
    /// <param name="fixtureGrupoModelo"></param>
    /// <param name="recomendadorMotorizacion"></param>
    public class ModeloVehiculoRepuestoSeeder(IFixtureGrupoModelo fixtureGrupoModelo,
        IRecomendadorMotorizacion recomendadorMotorizacion) : SeederBase<ModeloVehiculoRepuesto>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureGrupoModelo.GetGruposModelo()
                .SelectMany(grupo => grupo.Modelos)
                .SelectMany(modelo => recomendadorMotorizacion.GetRepuestos(modelo.Motorizacion).Select(repuesto => new
                {
                    ModeloVehiculoId = modelo.Id,
                    RepuestoId = repuesto.Id
                }));
        }
    }
}
