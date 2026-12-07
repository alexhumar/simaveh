using Microsoft.OpenApi.Models;

namespace SiMaVeh.Api.Contrato.Interfaces
{
    /// <summary>
    /// Describe en el contrato la operacion de proximos mantenimientos (fuera del prefijo OData) y sus esquemas.
    /// </summary>
    public interface IDescriptorContratoProximosMantenimientos
    {
        /// <summary>
        /// Agrega el path y los esquemas al documento.
        /// </summary>
        /// <param name="documento"></param>
        void Agregar(OpenApiDocument documento);
    }
}
