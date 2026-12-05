using Microsoft.OpenApi.Models;
using System.Collections.Generic;

namespace SiMaVeh.Api.Contrato.Interfaces
{
    /// <summary>
    /// Describe la seguridad en el contrato OpenAPI: esquema bearer, operaciones protegidas y roles requeridos.
    /// </summary>
    public interface IDescriptorSeguridadContrato
    {
        /// <summary>
        /// Agrega el esquema de seguridad bearer (JWT) a los componentes del documento.
        /// </summary>
        void AgregarEsquema(OpenApiDocument documento);

        /// <summary>
        /// Declara que la operacion requiere el esquema bearer y documenta la respuesta 401.
        /// </summary>
        void RequiereAutenticacion(OpenApiOperation operacion);

        /// <summary>
        /// Declara los roles que pueden ejecutar la operacion (extension x-simaveh-roles) y documenta la respuesta 403.
        /// </summary>
        void RequiereRoles(OpenApiOperation operacion, IEnumerable<string> roles);
    }
}
