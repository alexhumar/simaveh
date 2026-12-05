using FluentValidation.AspNetCore;
using Lamar;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Extensions;
using SiMaVeh.Api.Inicializacion;
using SiMaVeh.Api.Model;
using SiMaVeh.DataAccess;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain;
using SiMaVeh.Domain.BusinessLogic.Entities;

namespace SiMaVeh.Api
{
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="configuration"></param>
    public class Startup(IConfiguration configuration)
    {
        private readonly IConfiguration configuration = configuration;
        private readonly SiMaVehODataModelBuilder odataModelBuilder = new(new EntityTypeGetter());

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// </summary>
        /// <param name="services"></param>
        public void ConfigureServices(IServiceCollection services)
        {
            //El modelo EDM se construye una sola vez y se comparte entre el ruteo OData y el resto de la aplicacion (ej: UriParser).
            var edmModel = odataModelBuilder.GetEdmModel();
            services.AddSingleton(edmModel);

            var connection = configuration.GetConnectionString("DefaultConnection");
            var serverVersion = ServerVersion.AutoDetect(connection);
            services
                .AddDbContext<SiMaVehContext>(options => options
                    .UseLazyLoadingProxies()
                    .UseMySql(connection,
                              serverVersion,
                              mySqlOptions =>
                              {
                                  //Esto es para reintentar automaticamente comandos fallidos a la BD. Lo habilite a raiz del uso de Migrations.
                                  mySqlOptions.EnableRetryOnFailure().MigrationsAssembly(typeof(SiMaVehContext).Assembly.FullName);
                              })
                );

            //Cuentas y roles (ASP.NET Identity): misma base, contexto y migraciones propios.
            services.AddDbContext<SiMaVehIdentidadContext>(options => options
                .UseMySql(connection,
                          serverVersion,
                          mySqlOptions => mySqlOptions
                              .EnableRetryOnFailure()
                              .MigrationsAssembly(typeof(SiMaVehIdentidadContext).Assembly.FullName)
                              .MigrationsHistoryTable(SiMaVehIdentidadContext.TablaHistorialMigraciones)));

            services.AgregarSeguridad(configuration);

            //Migraciones (dominio e Identity) y administrador inicial, antes de atender pedidos.
            services.AddHostedService<InicializadorBaseDatos>();

            services.AddControllers(mvcOptions =>
            {
                //Matriz de acceso por entity set (escrituras segun rol) para los controllers OData.
                mvcOptions.AgregarFiltrosSeguridad();

                // add custom binder to beginning of collection
                // options.ModelBinderProviders.Insert(0, new ProvinciaEntityBinderProvider());

                //TODO: Esto es para habilitar el soporte legacy para IRouter. Habria que ver como reemplazarlo!
                mvcOptions.EnableEndpointRouting = false;
            }).AddOData(opt => opt.AddRouteComponents(UriConstants.PrefijoRutaOData, edmModel));

            services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters();
        }

        public void ConfigureContainer(ServiceRegistry services)
        {
            services.IncludeRegistry<ApiRegistry>();
            services.IncludeRegistry<DomainRegistry>();
            services.IncludeRegistry<DataAccessRegistry>();
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                //Las excepciones se manejan mediante la clase ResponseExceptionFilter
                //app.UseDeveloperExceptionPage();
            }

            app.ConfigureCustomExceptionMiddleware();

            app.ConfigurarSwaggerUI();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
