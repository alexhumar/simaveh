using Microsoft.AspNetCore.OData.Formatter.Deserialization;
using Microsoft.AspNetCore.OData.Formatter.Wrapper;
using Microsoft.OData;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;
using SiMaVeh.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Deserializador de los cuerpos de POST, PUT y PATCH: lee los enlaces de las relaciones simples y rechaza las entidades
    /// anidadas y las colecciones.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Un enlace <c>Navegacion@odata.bind</c> a una entidad existente se acepta en las relaciones simples (decision del
    /// 2026-12-26): no se asigna aca, sino que se guarda en el pedido (<see cref="AplicadorEnlaces.ClaveEnlaces"/>) para que
    /// la accion lo asigne con el metodo de relacion del dominio y guarde todo junto (<see cref="AplicadorEnlaces"/>). OData,
    /// por defecto, pondria en la navegacion una entidad nueva con solo la clave.
    /// </para>
    /// <para>
    /// OData tambien admite entidades anidadas (deep insert, delta anidado) y enlaces a colecciones. La API no: un alta
    /// podria crear o modificar entidades relacionadas sin pasar por la matriz de acceso ni por sus validadores, y los
    /// elementos de una coleccion se agregan y quitan con $ref.
    /// La excepcion la convierte el formatter de OData en un error de ModelState: el pedido responde 400 con el mensaje.
    /// </para>
    /// <para>
    /// Ademas, los textos se recortan al leerlos (decision del 2026-12-26): asi un texto con solo espacios llega vacio y
    /// lo rechaza el validador, y los controles de formato y de duplicados no dependen de espacios de mas. Los codigos
    /// que se escriben en mayusculas (patente, codigo postal, codigo ISO de moneda) se pasan a mayusculas.
    /// </para>
    /// </remarks>
    public class DeserializadorCuerpos(IODataDeserializerProvider deserializerProvider) : ODataResourceDeserializer(deserializerProvider)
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
            if (nombre != null && structuredType?.FindProperty(nombre) is IEdmNavigationProperty navegacion)
            {
                if (navegacion.Type.IsCollection())
                {
                    throw new ODataException(string.Format(MensajesApi.ColeccionEnCuerpo, nombre));
                }

                var enlaces = resourceInfoWrapper.NestedItems.OfType<ODataEntityReferenceLinkWrapper>().ToList();
                if (enlaces.Count != 1 || resourceInfoWrapper.NestedItems.Count != 1)
                {
                    throw new ODataException(string.Format(MensajesApi.RelacionEnCuerpo, nombre));
                }

                GuardarEnlace(readContext, new EnlaceCuerpo(nombre, enlaces[0].EntityReferenceLink.Url));
                return;
            }

            base.ApplyNestedProperty(resource, resourceInfoWrapper, structuredType, readContext);
        }

        private static void GuardarEnlace(ODataDeserializerContext readContext, EnlaceCuerpo enlace)
        {
            var items = readContext.Request.HttpContext.Items;
            if (items[AplicadorEnlaces.ClaveEnlaces] is not List<EnlaceCuerpo> enlaces)
            {
                items[AplicadorEnlaces.ClaveEnlaces] = enlaces = [];
            }

            enlaces.Add(enlace);
        }
    }
}
