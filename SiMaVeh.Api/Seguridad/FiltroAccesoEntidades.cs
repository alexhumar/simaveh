using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Aplica <see cref="IPoliticaAccesoEntidades"/> a los controllers OData: las lecturas pasan (alcanza con estar
    /// autenticado, lo exige la politica por defecto) y las escrituras requieren uno de los roles del entity set.
    /// </summary>
    /// <remarks>
    /// Se registra como filtro global, asi no hay que decorar cada controller. El nombre del controller es el
    /// del entity set (convencion de la API: PaisesController atiende /simaveh/Paises).
    /// </remarks>
    public class FiltroAccesoEntidades(IPoliticaAccesoEntidades politica) : IAsyncAuthorizationFilter
    {
        private readonly IPoliticaAccesoEntidades politica = politica;

        /// <inheritdoc/>
        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.ActionDescriptor is not ControllerActionDescriptor accion
                || !typeof(ODataController).IsAssignableFrom(accion.ControllerTypeInfo)
                || EsLectura(context.HttpContext.Request.Method))
            {
                return Task.CompletedTask;
            }

            var usuario = context.HttpContext.User;
            if (usuario.Identity?.IsAuthenticated != true)
            {
                context.Result = new UnauthorizedResult();
            }
            else if (!politica.RolesConEscritura(accion.ControllerName).Any(usuario.IsInRole))
            {
                context.Result = new ForbidResult();
            }

            return Task.CompletedTask;
        }

        private static bool EsLectura(string metodo) =>
            HttpMethods.IsGet(metodo) || HttpMethods.IsHead(metodo) || HttpMethods.IsOptions(metodo);
    }
}
