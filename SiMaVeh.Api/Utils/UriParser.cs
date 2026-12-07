using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Microsoft.OData.UriParser;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Utils.Interfaces;
using System;
using System.Globalization;
using System.Linq;

namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// Interpreta los enlaces de los $ref (<c>@odata.id</c>) con el modelo EDM.
    /// </summary>
    /// <param name="edmModel"></param>
    public class UriParser(IEdmModel edmModel) : IUriParser
    {
        private readonly IEdmModel edmModel = edmModel;

        /// <inheritdoc/>
        public bool TryParsearEnlace<TRelatedBe, TKey>(Uri enlace, out TKey clave)
        {
            clave = default;
            if (enlace == null || !enlace.IsAbsoluteUri)
            {
                return false;
            }

            try
            {
                var raiz = new Uri($"{enlace.GetLeftPart(UriPartial.Authority)}/{UriConstants.PrefijoRutaOData}/");
                var ruta = new ODataUriParser(edmModel, raiz, enlace).ParsePath();

                //Solo la forma Set(clave): ni colecciones, ni navegaciones, ni propiedades.
                if (ruta.Count != 2 || ruta.FirstSegment is not EntitySetSegment entitySet || ruta.LastSegment is not KeySegment segmentoClave)
                {
                    return false;
                }

                //El entity set tiene que ser del tipo de la navegacion (o de un derivado: Automoviles para Vehiculo).
                var tipo = edmModel.GetAnnotationValue<ClrTypeAnnotation>(entitySet.EntitySet.EntityType())?.ClrType;
                if (tipo == null || !typeof(TRelatedBe).IsAssignableFrom(tipo))
                {
                    return false;
                }

                clave = (TKey)Convert.ChangeType(segmentoClave.Keys.Single().Value, typeof(TKey), CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception e) when (e is ODataException or InvalidCastException or FormatException or OverflowException or InvalidOperationException)
            {
                return false;
            }
        }
    }
}
