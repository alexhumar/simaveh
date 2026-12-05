using SiMaVeh.Domain.DataSeed.Fixtures.Provincia.Interfaces;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.DataAccess.DataSeed.Seeders
{
    /// <summary>
    /// Seeder de Provincia
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="fixtureProvincia"></param>
    public class ProvinciaSeeder(IFixtureProvincia fixtureProvincia) : SeederBase<Provincia>
    {
        private readonly IFixtureProvincia fixtureProvincia = fixtureProvincia;

        /// <summary>
        /// Genera las Provincias default
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<object> GetSeeds()
        {
            var result = new List<object>();

            //HasData no admite navegaciones: para no agregar propiedades de clave foranea al modelo, se usan tipos anonimos
            //que especifican la shadow property que EF Core usa internamente (por ejemplo, PaisId en Provincia).
            foreach (var provinciasPorPais in fixtureProvincia.GetProvincias())
            {
                var idPais = provinciasPorPais.Key;
                result.AddRange(provinciasPorPais.Value.Select(provincia => new
                {
                    provincia.Id,
                    provincia.Nombre,
                    PaisId = idPais
                }));
            }

            return result;
        }
    }
}
