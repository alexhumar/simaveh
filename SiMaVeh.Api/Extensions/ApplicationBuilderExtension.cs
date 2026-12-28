using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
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
        /// Swagger UI, ruteo, CORS (si hay origenes configurados), limite de pedidos, autenticacion, autorizacion y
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
