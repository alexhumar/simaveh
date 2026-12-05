using Microsoft.OpenApi.Models;

namespace SiMaVeh.Api.Contrato.Interfaces
{
    /// <summary>
    /// Describe en el contrato las operaciones de /auth (sesion y cuentas), que no salen del modelo EDM.
    /// </summary>
    public interface IDescriptorContratoAutenticacion
    {
        /// <summary>
        /// Agrega los paths y los esquemas de /auth al documento.
        /// </summary>
        void Agregar(OpenApiDocument documento);
    }
}
