using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OData.Extensions;
using Microsoft.OData.UriParser;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Aplica <see cref="IPoliticaAccesoEntidades"/> a los pedidos OData: las lecturas pasan (alcanza con estar
    /// autenticado, lo exige la politica por defecto) y las escrituras requieren uno de los roles del entity set.
    /// </summary>
    /// <remarks>
    /// Se registra como filtro global, asi no hay que decorar cada controller. El entity set sale de la ruta OData del
    /// pedido (primer segmento: Paises, Marcas(1)/Categorias/$ref, ...), no del nombre del controller. Un pedido de
    /// escritura OData sin entity set reconocible queda con la politica por defecto (solo Administrador).
    /// Los pedidos que no son OData (/auth, /version) no pasan por aca.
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

            var entitySet = (ruta.FirstSegment as EntitySetSegment)?.EntitySet.Name ?? string.Empty;
            if (http.User.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult();
            }
            else if (!politica.RolesConEscritura(entitySet).Any(http.User.IsInRole))
            {
                context.Result = new ForbidResult();
            }

            return Task.CompletedTask;
        }

        private static bool EsLectura(string metodo) =>
            HttpMethods.IsGet(metodo) || HttpMethods.IsHead(metodo) || HttpMethods.IsOptions(metodo);
    }
}
