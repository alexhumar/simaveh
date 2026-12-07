using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using SiMaVeh.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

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
                Tags = [new OpenApiTag { Name = Tag }],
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
                        Schema = new OpenApiSchema { Type = "integer", Format = "int64" }
                    }
                ],
                Responses = new OpenApiResponses
                {
                    ["200"] = new OpenApiResponse
                    {
                        Description = "Proximos mantenimientos: primero los vencidos, despues los proximos y al final los que estan al dia.",
                        Content = new Dictionary<string, OpenApiMediaType>
                        {
                            ["application/json"] = new() { Schema = new OpenApiSchema { Type = "array", Items = Ref(EsquemaProximoMantenimiento) } }
                        }
                    },
                    ["404"] = new OpenApiResponse { Description = "No existe el vehiculo o no es de la cuenta." }
                }
            };
            seguridad.RequiereAutenticacion(operacion);

            var item = new OpenApiPathItem();
            item.Operations[OperationType.Get] = operacion;
            documento.Paths[$"/{UriConstants.ProximosMantenimientos}"] = item;
        }

        private static void AgregarEsquemas(IDictionary<string, OpenApiSchema> esquemas)
        {
            static OpenApiSchema Entero() => new() { Type = "integer", Format = "int64" };
            static OpenApiSchema Decimal(bool nullable = false, string descripcion = null) =>
                new() { Type = "number", Format = "decimal", Nullable = nullable, Description = descripcion };
            static OpenApiSchema Fecha(string descripcion) => new() { Type = "string", Format = "date", Nullable = true, Description = descripcion };

            esquemas[EsquemaEstado] = new OpenApiSchema
            {
                Type = "string",
                Enum = [.. Enum.GetNames<EstadoProximoMantenimiento>().Select(n => new OpenApiString(n))],
                Description = "Vencido: se alcanzo el kilometraje o la fecha de vencimiento. Proximo: faltan pocos kilometros o dias. AlDia: todavia falta."
            };

            esquemas[EsquemaProximoMantenimiento] = new OpenApiSchema
            {
                Type = "object",
                Properties = new Dictionary<string, OpenApiSchema>
                {
                    ["vehiculoId"] = Entero(),
                    ["vehiculo"] = new() { Type = "string", Description = "Patente del vehiculo." },
                    ["repuestoId"] = Entero(),
                    ["repuesto"] = new() { Type = "string", Description = "Codigo identificador del repuesto." },
                    ["targetMantenimiento"] = new() { Type = "string", Nullable = true, Description = "Lo que se mantiene (pieza, aceite o fluido)." },
                    ["estado"] = Ref(EsquemaEstado),
                    ["kilometrajeActual"] = Decimal(descripcion: "Mayor kilometraje conocido: el del vehiculo o el de sus servicios."),
                    ["sinHistorial"] = new() { Type = "boolean", Description = "Nunca se reemplazo: se cuenta desde 0 km y el 1/1 del anio de fabricacion." },
                    ["kilometrajeUltimoReemplazo"] = Decimal(nullable: true),
                    ["fechaUltimoReemplazo"] = Fecha("Fecha de fin del servicio del ultimo reemplazo."),
                    ["kilometrajeVencimiento"] = Decimal(nullable: true, descripcion: "Vacio si la periodicidad no tiene kilometros."),
                    ["fechaVencimiento"] = Fecha("Vacia si la periodicidad no tiene plazo de tiempo."),
                    ["kilometrosRestantes"] = Decimal(nullable: true, descripcion: "Negativo si ya vencio."),
                    ["diasRestantes"] = new() { Type = "integer", Format = "int32", Nullable = true, Description = "Negativo si ya vencio." }
                },
                Required = new HashSet<string> { "vehiculoId", "vehiculo", "repuestoId", "repuesto", "estado", "kilometrajeActual", "sinHistorial" }
            };
        }

        private static OpenApiSchema Ref(string id) => new() { Reference = new OpenApiReference { Type = ReferenceType.Schema, Id = id } };
    }
}
