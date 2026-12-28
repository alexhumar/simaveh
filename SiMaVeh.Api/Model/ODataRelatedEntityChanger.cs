using Microsoft.AspNetCore.Http;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Models.Interfaces;
using System;
using System.Net;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// ODataRelatedEntityChanger. Antes de guardar, valida la entidad que resulta del cambio, como el PATCH: las reglas que
    /// dependen de una relacion (monedas distintas en un tipo de cambio, DNI segun el tipo de documento, periodicidad por
    /// defecto sin modelo) se controlan al asignarla. Si no es valida, lanza <see cref="ExcepcionCambioRechazado"/> (400).
    /// </summary>
    /// <param name="uriParser"></param>
    /// <param name="relatedEntityChanger"></param>
    /// <param name="validadorEntidades"></param>
    public class ODataRelatedEntityChanger(IUriParser uriParser,
        IRelatedEntityChanger relatedEntityChanger,
        IValidadorEntidades validadorEntidades) : IODataRelatedEntityChanger
    {
        private readonly IUriParser uriParser = uriParser;
        private readonly IRelatedEntityChanger relatedEntityChanger = relatedEntityChanger;
        private readonly IValidadorEntidades validadorEntidades = validadorEntidades;

        /// <inheritdoc/>
        public Task<HttpStatusCode> TryChangeRelatedEntityAsync<TTargetBe, TTargetBeId, TRelatedBe, TRelatedBeId>(HttpRequest request, TTargetBeId targetBeKey, Uri relatedBeLink)
            where TTargetBe : DomainMember<TTargetBeId>, IEntityChanger<TRelatedBe, TRelatedBeId, TTargetBe, TTargetBeId>
            where TRelatedBe : DomainMember<TRelatedBeId>
        {
            return TryChangeRelatedEntityAsync<TTargetBe, TTargetBeId, TRelatedBe, TRelatedBeId>(request, targetBeKey, relatedBeLink,
                (targetBe, relatedBe) => targetBe.Cambiar(relatedBe));
        }

        /// <inheritdoc/>
        public async Task<HttpStatusCode> TryChangeRelatedEntityAsync<TTargetBe, TTargetBeId, TRelatedBe, TRelatedBeId>(HttpRequest request, TTargetBeId targetBeKey, Uri relatedBeLink, Action<TTargetBe, TRelatedBe> cambio)
            where TTargetBe : DomainMember<TTargetBeId>
            where TRelatedBe : DomainMember<TRelatedBeId>
        {
            if ((relatedBeLink == null) || !HttpMethods.IsPut(request.Method))
            {
                return HttpStatusCode.BadRequest;
            }

            if (!uriParser.TryParsearEnlace<TRelatedBe, TRelatedBeId>(relatedBeLink, out var relatedBeKey))
            {
                return HttpStatusCode.BadRequest;
            }

            var result = await relatedEntityChanger.TryChangeRelatedEntityAsync(targetBeKey, relatedBeKey, cambio, ValidarAsync);

            return result ? HttpStatusCode.NoContent : HttpStatusCode.NotFound;
        }

        private async Task ValidarAsync<TTargetBe>(TTargetBe entidad)
        {
            var errores = await validadorEntidades.ValidarSegunTipoAsync(entidad);
            if (errores.Count > 0)
            {
                throw new ExcepcionCambioRechazado(errores);
            }
        }
    }
}
