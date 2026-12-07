using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OData.Extensions;
using Microsoft.OData.UriParser;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Domain.Constants;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Aplica las reglas de propiedad que los filtros globales de EF no cubren (<see cref="IVerificadorPropiedad"/>),
    /// a partir de la ruta OData del pedido. Lo ajeno responde 404: no se revela que existe.
    /// </summary>
    /// <remarks>
    /// - Usuarios(k): solo el propio (lectura y escritura, incluidas sus navegaciones y altas desde el padre).
    /// - Escrituras sobre Telefonos(k): solo los telefonos propios (los de reparadores son de solo lectura).
    /// - $ref a la navegacion Usuario (dueno del vehiculo) o Persona (del telefono): solo hacia el propio Usuario.
    /// Es un filtro de accion (corre despues del binding) para poder leer el enlace del cuerpo de los $ref.
    /// </remarks>
    public class FiltroPropiedadEntidades(IVerificadorPropiedad verificador) : IAsyncActionFilter
    {
        private static readonly string[] NavegacionesAPersona = [nameof(Vehiculo.Usuario), nameof(Telefono.Persona)];

        /// <inheritdoc/>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var ruta = context.HttpContext.ODataFeature().Path;
            if (ruta != null && !await PermitidoAsync(ruta.ToList(), context))
            {
                context.Result = new NotFoundResult();
                return;
            }

            await next();
        }

        private async Task<bool> PermitidoAsync(System.Collections.Generic.List<ODataPathSegment> segmentos, ActionExecutingContext context)
        {
            var entitySet = (segmentos.FirstOrDefault() as EntitySetSegment)?.EntitySet.Name;
            var clave = segmentos.Count > 1 && segmentos[1] is KeySegment k ? k.Keys.First().Value : null;
            var metodo = context.HttpContext.Request.Method;
            var esEscritura = !(HttpMethods.IsGet(metodo) || HttpMethods.IsHead(metodo) || HttpMethods.IsOptions(metodo));

            if (entitySet == EntitySet.Usuario && clave != null && !verificador.PuedeAccederAUsuario(Convert.ToInt64(clave)))
            {
                return false;
            }

            if (entitySet == EntitySet.Telefono && clave != null && esEscritura
                && !await verificador.PuedeModificarTelefonoAsync(Convert.ToInt64(clave)))
            {
                return false;
            }

            var navegacionRef = segmentos.OfType<NavigationPropertyLinkSegment>().FirstOrDefault()?.NavigationProperty.Name;
            if (navegacionRef == null || !esEscritura || HttpMethods.IsDelete(metodo))
            {
                return true;
            }

            var enlace = context.ActionArguments.Values.OfType<Uri>().FirstOrDefault();
            if (NavegacionesAPersona.Contains(navegacionRef) && !verificador.PuedeReferenciarPersona(enlace))
            {
                return false;
            }

            //Agregar un telefono a un Usuario: tiene que ser propio (los de reparadores se ven, pero no se pueden tomar).
            //Un enlace invalido sigue hasta la accion, que responde 400.
            if (navegacionRef == nameof(Persona.Telefonos)
                && verificador.TryClaveDelEnlace<Telefono>(enlace, out var telefonoId)
                && !await verificador.PuedeModificarTelefonoAsync(telefonoId))
            {
                return false;
            }

            return true;
        }
    }
}
