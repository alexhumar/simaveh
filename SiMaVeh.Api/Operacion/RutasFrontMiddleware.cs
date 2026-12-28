using Microsoft.AspNetCore.Http;
using SiMaVeh.Api.Constants;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Cuando la API sirve el front (simaveh-ui compilado en wwwroot), lleva las rutas de sus pantallas (/, /marcas/1) a
    /// <see cref="UriConstants.PaginaFront"/>: la pantalla la resuelve el front en el navegador.
    /// </summary>
    /// <remarks>
    /// Las rutas de la API (<see cref="UriConstants.PrefijosApi"/>) y los archivos (con extension) siguen sin cambios: una
    /// ruta inexistente de la API o un archivo que falta no responden la pagina del front.
    /// </remarks>
    public class RutasFrontMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate next = next;

        public Task InvokeAsync(HttpContext context)
        {
            if (EsPantallaFront(context.Request))
            {
                context.Request.Path = $"/{UriConstants.PaginaFront}";
            }

            return next(context);
        }

        private static bool EsPantallaFront(HttpRequest pedido) =>
            (HttpMethods.IsGet(pedido.Method) || HttpMethods.IsHead(pedido.Method))
            && !Path.HasExtension(pedido.Path.Value)
            && !UriConstants.PrefijosApi.Any(prefijo => pedido.Path.StartsWithSegments($"/{prefijo}"));
    }
}
