using Microsoft.OpenApi;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace SiMaVeh.Api.Contrato
{
    /// <summary>
    /// Seguridad en el contrato OpenAPI (ver <see cref="IDescriptorSeguridadContrato"/>).
    /// </summary>
    /// <remarks>
    /// Cada operacion protegida declara su propio requisito de seguridad (no hay uno global): asi las anonimas
    /// no necesitan anularlo con una lista vacia.
    /// </remarks>
    public class DescriptorSeguridadContrato : IDescriptorSeguridadContrato
    {
        private const string EsquemaSeguridad = "bearer";

        /// <inheritdoc/>
        public void AgregarEsquema(OpenApiDocument documento)
        {
            documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            documento.Components.SecuritySchemes[EsquemaSeguridad] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = $"Token obtenido con POST /{UriConstants.Auth}/{UriConstants.AuthLogin}."
            };
        }

        /// <inheritdoc/>
        public void RequiereAutenticacion(OpenApiOperation operacion)
        {
            operacion.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(EsquemaSeguridad)] = []
                }
            ];
            operacion.Responses["401"] = new OpenApiResponse { Description = "Falta el token o no es valido (sesion vencida o cuenta modificada)." };
        }

        /// <inheritdoc/>
        public void RequiereRoles(OpenApiOperation operacion, IEnumerable<string> roles)
        {
            operacion.Extensions ??= new Dictionary<string, IOpenApiExtension>();
            operacion.Extensions[ExtensionesContrato.Roles] = new JsonNodeExtension(new JsonArray([.. roles.Select(r => (JsonNode)r)]));
            operacion.Responses["403"] = new OpenApiResponse { Description = "La cuenta no tiene un rol habilitado para esta operacion." };
        }
    }
}
