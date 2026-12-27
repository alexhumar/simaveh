using Microsoft.AspNetCore.OData.Formatter.Deserialization;
using Microsoft.AspNetCore.OData.Formatter.Wrapper;
using Microsoft.OData;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Deserializador de entidades que rechaza las relaciones en el cuerpo de POST, PUT y PATCH.
    /// </summary>
    /// <remarks>
    /// OData admite entidades anidadas (deep insert, delta anidado) y enlaces <c>@odata.bind</c> en el cuerpo. La API no:
    /// las relaciones se asignan con $ref, entre entidades existentes. Si se aceptaran, un alta podria crear o modificar
    /// entidades relacionadas sin pasar por la matriz de acceso ni por sus validadores.
    /// La excepcion la convierte el formatter de OData en un error de ModelState: el pedido responde 400 con el mensaje.
    /// <para>
    /// Ademas, los textos se recortan al leerlos (decision del 2026-12-26): asi un texto con solo espacios llega vacio y
    /// lo rechaza el validador, y los controles de formato y de duplicados no dependen de espacios de mas. Los codigos
    /// que se escriben en mayusculas (patente, codigo postal, codigo ISO de moneda) se pasan a mayusculas.
    /// </para>
    /// </remarks>
    public class DeserializadorSinRelaciones(IODataDeserializerProvider deserializerProvider) : ODataResourceDeserializer(deserializerProvider)
    {
        /// <summary>
        /// Propiedades que se guardan en mayusculas, por tipo (nombre completo del tipo EDM). El contrato las marca con
        /// x-simaveh-mayusculas, para que los clientes validen el formato sobre el mismo valor que la API.
        /// </summary>
        public static readonly IReadOnlySet<(string Tipo, string Propiedad)> EnMayusculas = new HashSet<(string, string)>
        {
            (typeof(Automovil).FullName, nameof(Automovil.Patente)),
            (typeof(Localidad).FullName, nameof(Localidad.CPA)),
            (typeof(Moneda).FullName, nameof(Moneda.Id))
        };

        /// <inheritdoc/>
        public override void ApplyStructuralProperty(object resource, ODataProperty structuralProperty,
            IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
        {
            if (structuralProperty?.Value is string texto)
            {
                texto = texto.Trim();
                structuralProperty.Value = EnMayusculas.Contains((structuredType?.FullName(), structuralProperty.Name))
                    ? texto.ToUpperInvariant()
                    : texto;
            }

            base.ApplyStructuralProperty(resource, structuralProperty, structuredType, readContext);
        }

        /// <inheritdoc/>
        public override void ApplyNestedProperty(object resource, ODataNestedResourceInfoWrapper resourceInfoWrapper,
            IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
        {
            var nombre = resourceInfoWrapper?.NestedResourceInfo?.Name;
            if (nombre != null && structuredType?.FindProperty(nombre) is IEdmNavigationProperty)
            {
                throw new ODataException(string.Format(MensajesApi.RelacionEnCuerpo, nombre));
            }

            base.ApplyNestedProperty(resource, resourceInfoWrapper, structuredType, readContext);
        }
    }
}
