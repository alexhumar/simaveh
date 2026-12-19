using SiMaVeh.Domain.DataSeed.Fixtures.GrupoModelo.Interfaces;
using SiMaVeh.Domain.DataSeed.Recomendaciones.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de modelo vehiculo
    /// </summary>
    /// <param name="fixtureGrupoModelo"></param>
    /// <param name="recomendadorMotorizacion"></param>
    public class ModeloVehiculoSeeder(IFixtureGrupoModelo fixtureGrupoModelo,
        IRecomendadorMotorizacion recomendadorMotorizacion) : SeederBase<ModeloVehiculo>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixtureGrupoModelo.GetGruposModelo().SelectMany(grupo => grupo.Modelos.Select(modelo => new
            {
                modelo.Id,
                modelo.Version,
                GrupoModeloId = grupo.Id,
                TipoFuenteEnergiaId = recomendadorMotorizacion.GetTipoFuenteEnergia(modelo.Motorizacion).Id
            }));
        }
    }
}
