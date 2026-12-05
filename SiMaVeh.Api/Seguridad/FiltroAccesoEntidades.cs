using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OData.Extensions;
using Microsoft.AspNetCore.OData.Routing;
using Microsoft.OData.UriParser;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Aplica <see cref="IPoliticaAccesoEntidades"/> a los pedidos OData: las lecturas pasan (alcanza con estar
    /// autenticado, lo exige la politica por defecto) y las escrituras requieren uno de los roles de la operacion.
    /// </summary>
    /// <remarks>
    /// Se registra como filtro global, asi no hay que decorar cada controller. La operacion y el entity set salen de
    /// la ruta OData del pedido (ver <see cref="Clasificar"/>); una escritura que no encaje queda solo para Administrador.
    /// Los pedidos que no son OData (/auth, /version) no pasan por aca. Que registros puede tocar cada cuenta lo deciden
    /// los filtros de propiedad, no este filtro.
    /// </remarks>
    public class FiltroAccesoEntidades(IPoliticaAccesoEntidades politica) : IAsyncAuthorizationFilter
    {
        /// <inheritdoc/>
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var http = context.HttpContext;
            var ruta = http.ODataFeature().Path;
            if (ruta == null || EsLectura(http.Request.Method))
            {
                return Task.CompletedTask;
            }

            var (operacion, entitySet, navegacion) = Clasificar(ruta, http.Request.Method);
            if (http.User.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult();
            }
            else if (!politica.Roles(operacion, entitySet, navegacion).Any(http.User.IsInRole))
            {
                context.Result = new ForbidResult();
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Operacion de escritura segun la forma de la ruta:
        /// POST Set → Alta; POST Set(k)/Navegacion → AltaDesdePadre; PUT/PATCH Set(k) y cualquier $ref → Modificacion;
        /// DELETE Set(k) → Baja. Otra forma → Modificacion sin entity set (solo Administrador).
        /// </summary>
        private static (OperacionEntidad Operacion, string EntitySet, string Navegacion) Clasificar(ODataPath ruta, string metodo)
        {
            var segmentos = ruta.ToList();
            var entitySet = (segmentos.FirstOrDefault() as EntitySetSegment)?.EntitySet.Name;
            if (entitySet == null)
            {
                return (OperacionEntidad.Modificacion, string.Empty, null);
            }

            if (segmentos.Any(s => s is NavigationPropertyLinkSegment))
            {
                return (OperacionEntidad.Modificacion, entitySet, null);
            }

            return segmentos.Count switch
            {
                1 when HttpMethods.IsPost(metodo) => (OperacionEntidad.Alta, entitySet, null),
                2 when segmentos[1] is KeySegment && (HttpMethods.IsPut(metodo) || HttpMethods.IsPatch(metodo)) => (OperacionEntidad.Modificacion, entitySet, null),
                2 when segmentos[1] is KeySegment && HttpMethods.IsDelete(metodo) => (OperacionEntidad.Baja, entitySet, null),
                3 when segmentos[1] is KeySegment && segmentos[2] is NavigationPropertySegment nav && HttpMethods.IsPost(metodo)
                    => (OperacionEntidad.AltaDesdePadre, entitySet, nav.NavigationProperty.Name),
                _ => (OperacionEntidad.Modificacion, string.Empty, null)
            };
        }

        private static bool EsLectura(string metodo) =>
            HttpMethods.IsGet(metodo) || HttpMethods.IsHead(metodo) || HttpMethods.IsOptions(metodo);
    }
}
