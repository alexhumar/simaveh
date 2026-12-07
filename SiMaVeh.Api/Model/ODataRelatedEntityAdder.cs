using Microsoft.AspNetCore.Http;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Models.Interfaces;
using System;
using System.Net;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// ODataRelatedEntityAdder
    /// </summary>
    /// <remarks>
    /// Constructor
    /// </remarks>
    /// <param name="uriParser"></param>
    /// <param name="relatedEntityAdder"></param>
    public class ODataRelatedEntityAdder(IUriParser uriParser,
        IRelatedEntityAdder relatedEntityAdder) : IODataRelatedEntityAdder
    {
        private readonly IUriParser uriParser = uriParser;
        private readonly IRelatedEntityAdder relatedEntityAdder = relatedEntityAdder;

        /// <summary>
        /// TryAddRelatedEntityAsync
        /// </summary>
        /// <typeparam name="TTargetBe"></typeparam>
        /// <typeparam name="TTargetBeId"></typeparam>
        /// <typeparam name="TRelatedBe"></typeparam>
        /// <typeparam name="TRelatedBeId"></typeparam>
        /// <param name="request"></param>
        /// <param name="targetBeKey"></param>
        /// <param name="relatedBeLink"></param>
        /// <returns></returns>
        public async Task<HttpStatusCode> TryAddRelatedEntityAsync<TTargetBe, TTargetBeId, TRelatedBe, TRelatedBeId>(HttpRequest request, TTargetBeId targetBeKey, Uri relatedBeLink)
            where TTargetBe : DomainMember<TTargetBeId>, ICollectionManager<TRelatedBe, TRelatedBeId, TTargetBe, TTargetBeId>
            where TRelatedBe : DomainMember<TRelatedBeId>
        {
            if ((relatedBeLink == null) || !HttpMethods.IsPost(request.Method))
            {
                return HttpStatusCode.BadRequest;
            }

            if (!uriParser.TryParsearEnlace<TRelatedBe, TRelatedBeId>(relatedBeLink, out var relatedBeKey))
            {
                return HttpStatusCode.BadRequest;
            }

            var result = await relatedEntityAdder.TryAddRelatedEntityAsync<TTargetBe, TTargetBeId, TRelatedBe, TRelatedBeId>(targetBeKey, relatedBeKey);

            return result ? HttpStatusCode.NoContent : HttpStatusCode.NotFound;
        }
    }
}
