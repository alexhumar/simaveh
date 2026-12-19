using SiMaVeh.Domain.DataSeed.Fixtures.Pieza.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de pieza
    /// </summary>
    /// <param name="fixturePieza"></param>
    public class PiezaSeeder(IFixturePieza fixturePieza) : SeederBase<Pieza>
    {
        /// <summary>
        /// Genera los datos default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            return fixturePieza.GetPiezas().Select(pieza => new
            {
                pieza.Id,
                pieza.Nombre,
                pieza.Descripcion,
                UbicacionPiezaId = pieza.UbicacionPieza?.Id
            });
        }
    }
}
