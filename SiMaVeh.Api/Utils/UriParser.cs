using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Utils.Interfaces;
using System;
using System.Linq;

namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// UriParser
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="edmModel"></param>
    public class UriParser(IEdmModel edmModel) : IUriParser
    {
        private readonly IEdmModel edmModel = edmModel;

        /// <summary>
        /// GetKeyFromRelatedEntityUri
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <param name="uri"></param>
        /// <returns></returns>
        public TKey GetKeyFromRelatedEntityUri<TKey>(Uri uri)
        {
            var oDataUriParser = new ODataUriParser(edmModel,
                new Uri($"{uri.Scheme}://{uri.Host}:{uri.Port}/{UriConstants.PrefijoRutaOData}/"), uri);
            var oDataKeySegment = (KeySegment)oDataUriParser.ParsePath().LastSegment;

            if (oDataKeySegment != null && oDataKeySegment.Keys.Any())
            {
                var clave = oDataKeySegment.Keys.FirstOrDefault().Value;

                return (TKey)Convert.ChangeType(clave, typeof(TKey));
            }

            return default;
        }

        /// <inheritdoc/>
        public string GetEntitySetFromRelatedEntityUri(Uri uri)
        {
            var oDataUriParser = new ODataUriParser(edmModel,
                new Uri($"{uri.Scheme}://{uri.Host}:{uri.Port}/{UriConstants.PrefijoRutaOData}/"), uri);

            return (oDataUriParser.ParsePath().FirstSegment as EntitySetSegment)?.EntitySet.Name;
        }
    }
}