using Microsoft.AspNetCore.Builder;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.ErrorManagement.Middlewares;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Pipeline HTTP de la API. Lo usan Program y el host de pruebas, asi los tests ejercitan el mismo pipeline.
    /// </summary>
    public static class ApplicationBuilderExtension
    {
        /// <summary>
        /// Manejo de excepciones, Swagger UI, ruteo, limite de pedidos, autenticacion, autorizacion y controllers, en ese orden.
        /// </summary>
        /// <remarks>
        /// El limitador va despues del ruteo porque sus politicas se asignan por endpoint ([EnableRateLimiting]).
        /// </remarks>
        public static void UsarPipelineApi(this IApplicationBuilder app)
        {
            app.UseMiddleware<ResponseExceptionMiddleware>();
            app.ConfigurarSwaggerUI();
            app.UseRouting();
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
