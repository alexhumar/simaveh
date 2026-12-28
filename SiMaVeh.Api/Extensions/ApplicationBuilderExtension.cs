using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.ErrorManagement.Middlewares;
using SiMaVeh.Api.Operacion;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Pipeline HTTP de la API. Lo usan Program y el host de pruebas, asi los tests ejercitan el mismo pipeline.
    /// </summary>
    public static class ApplicationBuilderExtension
    {
        /// <summary>
        /// Encabezados reenviados (si hay proxies configurados), redireccion a HTTPS (opcional), manejo de excepciones,
        /// Swagger UI, front (si esta compilado en wwwroot), ruteo, CORS (si hay origenes configurados), limite de pedidos, autenticacion, autorizacion y
        /// controllers, en ese orden.
        /// </summary>
        /// <remarks>
        /// Los encabezados reenviados van primero: la IP y el esquema del cliente los usan la redireccion y el limitador.
        /// CORS va antes del limitador y de la autenticacion, asi la consulta previa (preflight) del navegador se responde
        /// sin sesion. El limitador va despues del ruteo porque sus politicas se asignan por endpoint ([EnableRateLimiting]).
        /// </remarks>
        /// <param name="app">Aplicacion.</param>
        /// <param name="redirigirHttps">Redirigir a HTTPS (Program); el host de pruebas no lo hace.</param>
        public static void UsarPipelineApi(this IApplicationBuilder app, bool redirigirHttps = false)
        {
            var servicios = app.ApplicationServices;
            if (servicios.GetRequiredService<IOptions<OpcionesProxy>>().Value.Habilitado)
            {
                app.UseForwardedHeaders();
            }

            if (redirigirHttps)
            {
                app.UseHttpsRedirection();
            }

            app.UseMiddleware<ResponseExceptionMiddleware>();
            app.ConfigurarSwaggerUI();
            app.ServirFront();
            app.UseRouting();
            if (servicios.GetRequiredService<IOptions<OpcionesCors>>().Value.Habilitado)
            {
                app.UseCors();
            }

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }

        /// <summary>
        /// Sirve el front desde wwwroot, sin sesion y en el mismo origen que la API. Sin la pagina del front (desarrollo,
        /// tests), no hace nada.
        /// </summary>
        /// <remarks>
        /// La pagina se revalida siempre, para que una actualizacion se vea enseguida; los demas archivos llevan un hash en
        /// el nombre. Va antes del ruteo: los archivos no pasan por la autorizacion.
        /// </remarks>
        private static void ServirFront(this IApplicationBuilder app)
        {
            var archivos = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>().WebRootFileProvider;
            if (!archivos.GetFileInfo(UriConstants.PaginaFront).Exists)
            {
                return;
            }

            app.UseMiddleware<RutasFrontMiddleware>();
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = contexto =>
                {
                    if (contexto.File.Name == UriConstants.PaginaFront)
                    {
                        contexto.Context.Response.Headers[HeaderNames.CacheControl] = "no-cache";
                    }
                }
            });
        }

        /// <summary>
        /// Swagger UI (en /swagger) para explorar y probar el contrato OpenAPI que publica ContratoController.
        /// </summary>
        private static void ConfigurarSwaggerUI(this IApplicationBuilder app)
        {
            app.UseSwaggerUI(opciones =>
            {
                opciones.RoutePrefix = UriConstants.PrefijoSwaggerUI;
                opciones.DocumentTitle = "SiMaVeh API";
                opciones.SwaggerEndpoint($"/{UriConstants.ContratoOpenApiJson}", "SiMaVeh API");
            });
        }
    }
}
