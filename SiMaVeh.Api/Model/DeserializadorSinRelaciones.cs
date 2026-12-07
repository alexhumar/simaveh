using Microsoft.AspNetCore.OData.Formatter.Deserialization;
using Microsoft.AspNetCore.OData.Formatter.Wrapper;
using Microsoft.OData;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;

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
    /// </remarks>
    public class DeserializadorSinRelaciones(IODataDeserializerProvider deserializerProvider) : ODataResourceDeserializer(deserializerProvider)
    {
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
