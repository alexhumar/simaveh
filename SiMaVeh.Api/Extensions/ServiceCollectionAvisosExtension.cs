using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Avisos;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Composicion de los avisos de proximos mantenimientos, compartida por Program y el host de tests.
    /// </summary>
    /// <remarks>
    /// Solo registra las opciones: el servicio, la consulta y la calculadora se resuelven por la convencion de Lamar.
    /// </remarks>
    public static class ServiceCollectionAvisosExtension
    {
        /// <summary>
        /// Registra las opciones de anticipacion de los avisos (seccion "AvisosMantenimiento"), validadas al iniciar.
        /// </summary>
        public static IServiceCollection AgregarAvisos(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<OpcionesAvisosMantenimiento>()
                .Bind(configuration.GetSection(OpcionesAvisosMantenimiento.Seccion))
                .ValidateOnStart();
            services.AddSingleton<IValidateOptions<OpcionesAvisosMantenimiento>, ValidadorOpcionesAvisosMantenimiento>();

            return services;
        }
    }
}
