using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Operacion;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Composicion de la configuracion de operacion (CORS y proxies inversos), compartida por Program y el host de tests.
    /// </summary>
    public static class ServiceCollectionOperacionExtension
    {
        /// <summary>
        /// Registra las opciones "Cors" y "Proxy" (validadas al iniciar) y los configuradores de CORS y de los encabezados
        /// reenviados. El pipeline (<see cref="ApplicationBuilderExtension.UsarPipelineApi"/>) usa cada uno solo si esta configurado.
        /// </summary>
        public static IServiceCollection AgregarOperacion(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<OpcionesCors>()
                .Bind(configuration.GetSection(OpcionesCors.Seccion))
                .ValidateOnStart();
            services.AddSingleton<IValidateOptions<OpcionesCors>, ValidadorOpcionesCors>();
            services.AddCors();
            services.AddSingleton<IConfigureOptions<CorsOptions>, ConfiguradorCors>();

            services.AddOptions<OpcionesProxy>()
                .Bind(configuration.GetSection(OpcionesProxy.Seccion))
                .ValidateOnStart();
            services.AddSingleton<IValidateOptions<OpcionesProxy>, ValidadorOpcionesProxy>();
            services.AddSingleton<IConfigureOptions<ForwardedHeadersOptions>, ConfiguradorEncabezadosReenviados>();

            return services;
        }
    }
}
