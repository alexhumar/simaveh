using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.OData.Formatter.Deserialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.ErrorManagement;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Utils;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Registro de MVC, OData y la validacion de entidades.
    /// Lo usan Program y el host de pruebas, asi los tests ejercitan la misma configuracion.
    /// </summary>
    public static class ServiceCollectionApiExtension
    {
        /// <summary>
        /// Registra el modelo EDM (compartido por el ruteo OData y el resto de la aplicacion, ej: UriParser),
        /// los controllers con los filtros de seguridad, OData y la validacion de los cuerpos (<see cref="FiltroValidacion"/>).
        /// Los cuerpos de POST, PUT y PATCH llevan las relaciones simples solo como enlaces, que se aplican en la accion
        /// (<see cref="DeserializadorCuerpos"/>).
        /// </summary>
        /// <returns>El builder de MVC, para agregar application parts (lo necesita el host de pruebas).</returns>
        public static IMvcBuilder AgregarApi(this IServiceCollection services, IEdmModel edmModel)
        {
            services.AddSingleton(edmModel);

            return services
                //Matriz de acceso y propiedad de las entidades para los controllers OData.
                .AddControllers(mvcOptions =>
                {
                    mvcOptions.AgregarFiltrosSeguridad();
                    mvcOptions.Filters.Add<FiltroValidacion>();
                    //Todo 400 responde una lista de mensajes, tambien en las rutas OData.
                    mvcOptions.Filters.Add<FiltroFormatoErrores>();
                })
                .AddOData(opciones => opciones.AddRouteComponents(UriConstants.PrefijoRutaOData, edmModel,
                    servicios => servicios.AddSingleton<ODataResourceDeserializer, DeserializadorCuerpos>()));
        }
    }
}
