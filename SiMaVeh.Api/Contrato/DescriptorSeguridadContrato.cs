using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Api.Contrato
{
    /// <summary>
    /// Seguridad en el contrato OpenAPI (ver <see cref="IDescriptorSeguridadContrato"/>).
    /// </summary>
    /// <remarks>
    /// Cada operacion protegida declara su propio requisito de seguridad (no hay uno global): la version de
    /// Microsoft.OpenApi en uso no serializa una lista vacia, que es lo que haria falta para marcar las anonimas.
    /// </remarks>
    public class DescriptorSeguridadContrato : IDescriptorSeguridadContrato
    {
        private const string EsquemaSeguridad = "bearer";

        /// <inheritdoc/>
        public void AgregarEsquema(OpenApiDocument documento)
        {
            documento.Components.SecuritySchemes ??= new Dictionary<string, OpenApiSecurityScheme>();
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
                    [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = EsquemaSeguridad } }] = []
                }
            ];
            operacion.Responses["401"] = new OpenApiResponse { Description = "Falta el token o no es valido (sesion vencida o cuenta modificada)." };
        }

        /// <inheritdoc/>
        public void RequiereRoles(OpenApiOperation operacion, IEnumerable<string> roles)
        {
            var lista = new OpenApiArray();
            lista.AddRange(roles.Select(r => new OpenApiString(r)));
            operacion.Extensions[ExtensionesContrato.Roles] = lista;
            operacion.Responses["403"] = new OpenApiResponse { Description = "La cuenta no tiene un rol habilitado para esta operacion." };
        }
    }
}
