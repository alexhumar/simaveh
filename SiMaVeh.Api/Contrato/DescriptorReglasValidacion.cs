using FluentValidation;
using FluentValidation.Internal;
using FluentValidation.Validators;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Microsoft.OpenApi;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato.Interfaces;
using SiMaVeh.Api.Model;
using SiMaVeh.Domain.Validators.Reglas;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;

namespace SiMaVeh.Api.Contrato
{
    /// <summary>
    /// Publica en el contrato las reglas de los validadores del dominio (FluentValidation), para que los clientes
    /// validen lo mismo que la API antes de enviar.
    /// </summary>
    /// <remarks>
    /// Cada esquema recibe las reglas del validador de su tipo, solo sobre las propiedades que declara: las heredadas
    /// estan en el esquema del tipo base (allOf), que recibe las de su propio validador (el del tipo concreto lo incluye).
    /// <list type="bullet">
    /// <item>NotNull: la propiedad deja de ser nullable.</item>
    /// <item>NotEqual(""): minLength 1.</item>
    /// <item>GreaterThan / GreaterThanOrEqualTo / LessThan / LessThanOrEqualTo con un valor: minimum o maximum (exclusivo o no).</item>
    /// <item>MaximumLength / Length: maxLength y minLength.</item>
    /// <item>Matches: pattern, con el mensaje del validador en la extension x-simaveh-mensaje-patron.</item>
    /// <item>Comparacion con otra propiedad: extension x-simaveh-comparaciones en la propiedad.</item>
    /// <item>AlMenosUno: extension x-simaveh-al-menos-uno en el esquema.</item>
    /// </list>
    /// No se publican las reglas con condiciones (When/Unless), los predicados (Must) ni las de navegaciones.
    /// <para>
    /// Tambien marca con x-simaveh-mayusculas las propiedades que la API pasa a mayusculas al recibirlas
    /// (<see cref="DeserializadorSinRelaciones.EnMayusculas"/>): su formato se valida sobre el valor en mayusculas.
    /// </para>
    /// </remarks>
    public class DescriptorReglasValidacion(IEdmModel edmModel, IServiceScopeFactory scopes) : IDescriptorReglasValidacion
    {
        private readonly IEdmModel edmModel = edmModel;
        private readonly IServiceScopeFactory scopes = scopes;

        /// <inheritdoc/>
        public void Describir(IDictionary<string, IOpenApiSchema> esquemas)
        {
            using var scope = scopes.CreateScope();

            foreach (var tipo in edmModel.SchemaElements.OfType<IEdmStructuredType>())
            {
                var clr = edmModel.GetAnnotationValue<ClrTypeAnnotation>(tipo)?.ClrType;
                if (clr == null
                    || !esquemas.TryGetValue(((IEdmSchemaElement)tipo).FullName(), out var esquema)
                    || Propio(esquema) is not OpenApiSchema propio)
                {
                    continue;
                }

                MarcarMayusculas(propio, ((IEdmSchemaElement)tipo).FullName());

                if (scope.ServiceProvider.GetService(typeof(IValidator<>).MakeGenericType(clr)) is not IEnumerable<IValidationRule> reglas)
                {
                    continue;
                }

                foreach (var regla in reglas.Where(r => r is not IIncludeRule))
                {
                    foreach (var componente in regla.Components.Where(c => !c.HasCondition && !c.HasAsyncCondition))
                    {
                        Describir(propio, regla, componente);
                    }
                }
            }
        }

        private static void MarcarMayusculas(OpenApiSchema esquema, string tipo)
        {
            foreach (var (_, propiedad) in DeserializadorSinRelaciones.EnMayusculas.Where(m => m.Tipo == tipo))
            {
                if (esquema.Properties?.TryGetValue(propiedad, out var esquemaPropiedad) == true && esquemaPropiedad is OpenApiSchema conMayusculas)
                {
                    (conMayusculas.Extensions ??= new Dictionary<string, IOpenApiExtension>())[ExtensionesContrato.Mayusculas] =
                        new JsonNodeExtension(JsonValue.Create(true));
                }
            }
        }

        /// <summary>
        /// Parte del esquema con las propiedades que declara el tipo (en un tipo derivado, la que no es el $ref al base).
        /// </summary>
        private static OpenApiSchema Propio(IOpenApiSchema esquema) => esquema switch
        {
            OpenApiSchema { Properties.Count: > 0 } conPropiedades => conPropiedades,
            OpenApiSchema { AllOf: not null } derivado => derivado.AllOf.OfType<OpenApiSchema>().FirstOrDefault(p => p.Properties?.Count > 0),
            _ => null
        };

        private static void Describir(OpenApiSchema esquema, IValidationRule regla, IRuleComponent componente)
        {
            if (componente.Validator is IReglaAlMenosUno alMenosUno)
            {
                Agregar(esquema.Extensions ??= new Dictionary<string, IOpenApiExtension>(), ExtensionesContrato.AlMenosUno, new JsonObject
                {
                    ["propiedades"] = new JsonArray([.. alMenosUno.Propiedades.Select(p => (JsonNode)p)]),
                    ["nombre"] = regla.PropertyName,
                    ["mensaje"] = componente.GetUnformattedErrorMessage()
                });
                return;
            }

            if (regla.Member == null
                || esquema.Properties?.TryGetValue(regla.Member.Name, out var esquemaPropiedad) != true
                || esquemaPropiedad is not OpenApiSchema propiedad
                || propiedad.Type == null)
            {
                return;
            }

            switch (componente.Validator)
            {
                case INotNullValidator:
                    propiedad.Type &= ~JsonSchemaType.Null;
                    break;

                case IComparisonValidator { MemberToCompare: not null } comparacion:
                    Agregar(propiedad.Extensions ??= new Dictionary<string, IOpenApiExtension>(), ExtensionesContrato.Comparaciones, new JsonObject
                    {
                        ["operador"] = Operador(comparacion.Comparison),
                        ["propiedad"] = comparacion.MemberToCompare.Name
                    });
                    break;

                case IComparisonValidator { Comparison: Comparison.NotEqual, ValueToCompare: string vacio } when vacio.Length == 0:
                    propiedad.MinLength = Math.Max(propiedad.MinLength ?? 0, 1);
                    break;

                case IComparisonValidator comparacion when Numero(comparacion.ValueToCompare) is decimal valor:
                    Limitar(propiedad, comparacion.Comparison, valor);
                    break;

                case IRegularExpressionValidator patron:
                    propiedad.Pattern = patron.Expression;
                    (propiedad.Extensions ??= new Dictionary<string, IOpenApiExtension>())[ExtensionesContrato.MensajePatron] =
                        new JsonNodeExtension(JsonValue.Create(componente.GetUnformattedErrorMessage()));
                    break;

                case ILengthValidator largo:
                    if (largo.Max > 0)
                    {
                        propiedad.MaxLength = propiedad.MaxLength is int maximo ? Math.Min(maximo, largo.Max) : largo.Max;
                    }
                    if (largo.Min > 0)
                    {
                        propiedad.MinLength = Math.Max(propiedad.MinLength ?? 0, largo.Min);
                    }
                    break;
            }
        }

        /// <summary>
        /// Minimo o maximo numerico. Se conserva el limite mas estricto (los enteros ya traen el rango de su tipo).
        /// </summary>
        private static void Limitar(OpenApiSchema propiedad, Comparison comparacion, decimal valor)
        {
            var texto = valor.ToString(CultureInfo.InvariantCulture);

            //En OpenAPI 3.0 el limite exclusivo se publica como minimum/maximum mas exclusiveMinimum/exclusiveMaximum: true.
            //Se limpia solo el que estaba (asignar null a uno ausente publicaria exclusiveMinimum: false).
            switch (comparacion)
            {
                case Comparison.GreaterThan when !(Numero(propiedad.ExclusiveMinimum) >= valor || Numero(propiedad.Minimum) > valor):
                    propiedad.Minimum = null;
                    propiedad.ExclusiveMinimum = texto;
                    break;
                case Comparison.GreaterThanOrEqual when !(Numero(propiedad.ExclusiveMinimum) >= valor || Numero(propiedad.Minimum) >= valor):
                    if (propiedad.ExclusiveMinimum != null)
                    {
                        propiedad.ExclusiveMinimum = null;
                    }
                    propiedad.Minimum = texto;
                    break;
                case Comparison.LessThan when !(Numero(propiedad.ExclusiveMaximum) <= valor || Numero(propiedad.Maximum) < valor):
                    propiedad.Maximum = null;
                    propiedad.ExclusiveMaximum = texto;
                    break;
                case Comparison.LessThanOrEqual when !(Numero(propiedad.ExclusiveMaximum) <= valor || Numero(propiedad.Maximum) <= valor):
                    if (propiedad.ExclusiveMaximum != null)
                    {
                        propiedad.ExclusiveMaximum = null;
                    }
                    propiedad.Maximum = texto;
                    break;
            }
        }

        private static decimal? Numero(object valor) => valor switch
        {
            string texto => decimal.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out var numero) ? numero : null,
            byte or short or int or long or float or double or decimal => Convert.ToDecimal(valor, CultureInfo.InvariantCulture),
            _ => null
        };

        private static string Operador(Comparison comparacion) => comparacion switch
        {
            Comparison.Equal => "igual",
            Comparison.NotEqual => "distinto",
            Comparison.LessThan => "menor",
            Comparison.LessThanOrEqual => "menorOIgual",
            Comparison.GreaterThan => "mayor",
            Comparison.GreaterThanOrEqual => "mayorOIgual",
            _ => throw new ArgumentOutOfRangeException(nameof(comparacion), comparacion, null)
        };

        private static void Agregar(IDictionary<string, IOpenApiExtension> extensiones, string nombre, JsonObject regla)
        {
            var lista = extensiones.TryGetValue(nombre, out var existente) && existente is JsonNodeExtension { Node: JsonArray actual }
                ? actual
                : new JsonArray();
            lista.Add(regla);
            extensiones[nombre] = new JsonNodeExtension(lista);
        }
    }
}
