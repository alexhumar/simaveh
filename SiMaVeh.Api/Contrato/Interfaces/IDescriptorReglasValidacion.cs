using Microsoft.OpenApi;
using System.Collections.Generic;

namespace SiMaVeh.Api.Contrato.Interfaces
{
    /// <summary>
    /// Publica en los esquemas del contrato las reglas de los validadores del dominio.
    /// </summary>
    public interface IDescriptorReglasValidacion
    {
        /// <summary>
        /// Agrega a cada esquema de entidad las reglas de su validador: obligatoriedad, limites, largos y reglas entre campos.
        /// </summary>
        /// <param name="esquemas">Esquemas del documento, por nombre completo del tipo (ej. SiMaVeh.Domain.Models.Marca).</param>
        void Describir(IDictionary<string, IOpenApiSchema> esquemas);
    }
}
