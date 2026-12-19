using Microsoft.OpenApi;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using SiMaVeh.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;

namespace SiMaVeh.Api.Contrato
{
    /// <summary>
    /// Describe en el contrato GET /mantenimientos-proximos (ProximosMantenimientosController, fuera del prefijo OData) y sus
    /// esquemas. La seguridad de la operacion la declara <see cref="IDescriptorSeguridadContrato"/>.
    /// </summary>
    /// <remarks>
    /// Como /auth, esta ruta no sale del modelo EDM: se describe a mano. ContratoSeguridadTests verifica que la ruta registrada
    /// este en el contrato y viceversa. Los helpers private static que arman esquemas son funciones puras sin dependencias.
    /// </remarks>
    public class DescriptorContratoProximosMantenimientos(IDescriptorSeguridadContrato seguridad) : IDescriptorContratoProximosMantenimientos
    {
        private const string Tag = "ProximosMantenimientos";
        private const string EsquemaProximoMantenimiento = "ProximoMantenimiento";
        private const string EsquemaEstado = "EstadoProximoMantenimiento";

        /// <inheritdoc/>
        public void Agregar(OpenApiDocument documento)
        {
            AgregarEsquemas(documento.Components.Schemas);

            var operacion = new OpenApiOperation
            {
                Tags = new HashSet<OpenApiTagReference> { new(Tag) },
                OperationId = "ProximosMantenimientos.ListProximosMantenimientos",
                Summary = "Proximos mantenimientos de los vehiculos de la cuenta (el Administrador ve los de todos), ordenados por urgencia.",
                Description = "Se calculan en el momento a partir del kilometraje, los reemplazos hechos y la periodicidad de cada repuesto: " +
                    "vence por kilometros o por tiempo, lo que ocurra primero. Ver specs/02-dominio/mantenimiento.md.",
                Parameters =
                [
                    new OpenApiParameter
                    {
                        Name = "vehiculoId",
                        In = ParameterLocation.Query,
                        Required = false,
                        Description = "Solo los proximos mantenimientos de este vehiculo.",
                        Schema = new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int64" }
                    }
                ],
                Responses = new OpenApiResponses
                {
                    ["200"] = new OpenApiResponse
                    {
                        Description = "Proximos mantenimientos: primero los vencidos, despues los proximos y al final los que estan al dia.",
                        Content = new Dictionary<string, OpenApiMediaType>
                        {
                            ["application/json"] = new() { Schema = new OpenApiSchema { Type = JsonSchemaType.Array, Items = Ref(EsquemaProximoMantenimiento) } }
                        }
                    },
                    ["404"] = new OpenApiResponse { Description = "No existe el vehiculo o no es de la cuenta." }
                }
            };
            seguridad.RequiereAutenticacion(operacion);

            documento.Paths[$"/{UriConstants.ProximosMantenimientos}"] = new OpenApiPathItem { Operations = new() { [HttpMethod.Get] = operacion } };
        }

        private static void AgregarEsquemas(IDictionary<string, IOpenApiSchema> esquemas)
        {
            static OpenApiSchema Entero() => new() { Type = JsonSchemaType.Integer, Format = "int64" };
            static OpenApiSchema Decimal(bool nullable = false, string descripcion = null) =>
                new() { Type = nullable ? JsonSchemaType.Number | JsonSchemaType.Null : JsonSchemaType.Number, Format = "decimal", Description = descripcion };
            static OpenApiSchema Fecha(string descripcion) => new() { Type = JsonSchemaType.String | JsonSchemaType.Null, Format = "date", Description = descripcion };

            esquemas[EsquemaEstado] = new OpenApiSchema
            {
                Type = JsonSchemaType.String,
                Enum = [.. Enum.GetNames<EstadoProximoMantenimiento>().Select(n => (JsonNode)n)],
                Description = "Vencido: se alcanzo el kilometraje o la fecha de vencimiento. Proximo: faltan pocos kilometros o dias. AlDia: todavia falta."
            };

            esquemas[EsquemaProximoMantenimiento] = new OpenApiSchema
            {
                Type = JsonSchemaType.Object,
                Properties = new Dictionary<string, IOpenApiSchema>
                {
                    ["vehiculoId"] = Entero(),
                    ["vehiculo"] = new OpenApiSchema { Type = JsonSchemaType.String, Description = "Patente del vehiculo." },
                    ["repuestoId"] = Entero(),
                    ["repuesto"] = new OpenApiSchema { Type = JsonSchemaType.String, Description = "Codigo identificador del repuesto." },
                    ["targetMantenimiento"] = new OpenApiSchema { Type = JsonSchemaType.String | JsonSchemaType.Null, Description = "Lo que se mantiene (pieza, aceite o fluido)." },
                    ["estado"] = Ref(EsquemaEstado),
                    ["kilometrajeActual"] = Decimal(descripcion: "Mayor kilometraje conocido: el del vehiculo o el de sus servicios."),
                    ["sinHistorial"] = new OpenApiSchema { Type = JsonSchemaType.Boolean, Description = "Nunca se reemplazo: se cuenta desde 0 km y el 1/1 del anio de fabricacion." },
                    ["kilometrajeUltimoReemplazo"] = Decimal(nullable: true),
                    ["fechaUltimoReemplazo"] = Fecha("Fecha de fin del servicio del ultimo reemplazo."),
                    ["kilometrajeVencimiento"] = Decimal(nullable: true, descripcion: "Vacio si la periodicidad no tiene kilometros."),
                    ["fechaVencimiento"] = Fecha("Vacia si la periodicidad no tiene plazo de tiempo."),
                    ["kilometrosRestantes"] = Decimal(nullable: true, descripcion: "Negativo si ya vencio."),
                    ["diasRestantes"] = new OpenApiSchema { Type = JsonSchemaType.Integer | JsonSchemaType.Null, Format = "int32", Description = "Negativo si ya vencio." }
                },
                Required = new HashSet<string> { "vehiculoId", "vehiculo", "repuestoId", "repuesto", "estado", "kilometrajeActual", "sinHistorial" }
            };
        }

        private static OpenApiSchemaReference Ref(string id) => new(id);
    }
}
