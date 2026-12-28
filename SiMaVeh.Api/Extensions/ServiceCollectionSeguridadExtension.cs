using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Model.Interfaces;
using System;

namespace SiMaVeh.Api.Extensions
{
    /// <summary>
    /// Registro de la autenticacion (ASP.NET Identity + JWT), la autorizacion y los servicios de seguridad.
    /// Lo usan Program y el host de pruebas, asi los tests ejercitan la misma configuracion.
    /// </summary>
    /// <remarks>
    /// Los servicios se registran explicitamente (no por la convencion de Lamar), para que la configuracion de seguridad este en un solo lugar.
    /// El almacen de Identity (<see cref="SiMaVehIdentidadContext"/>) se registra aparte: PostgreSQL en Program, InMemory en tests.
    /// </remarks>
    public static class ServiceCollectionSeguridadExtension
    {
        /// <summary>
        /// Registra Identity, la autenticacion JWT, la politica por defecto (cuenta autenticada), el limite de intentos
        /// del login y los servicios de seguridad.
        /// </summary>
        public static IServiceCollection AgregarSeguridad(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<OpcionesAdministradorInicial>(configuration.GetSection(OpcionesAdministradorInicial.Seccion));
            services.AddOptions<OpcionesJwt>()
                .Bind(configuration.GetSection(OpcionesJwt.Seccion))
                .ValidateOnStart();
            services.AddSingleton<IPostConfigureOptions<OpcionesJwt>, ConfiguradorOpcionesJwt>();
            services.AddSingleton<IValidateOptions<OpcionesJwt>, ValidadorOpcionesJwt>();
            services.AddOptions<OpcionesLimiteLogin>()
                .Bind(configuration.GetSection(OpcionesLimiteLogin.Seccion))
                .ValidateOnStart();
            services.AddSingleton<IValidateOptions<OpcionesLimiteLogin>, ValidadorOpcionesLimiteLogin>();

            services.AddSingleton(TimeProvider.System);
            services.AddMemoryCache();
            services.AddHttpContextAccessor();

            services.AddSingleton<IPoliticaAccesoEntidades, PoliticaAccesoEntidades>();
            services.AddSingleton<IProveedorClaveFirma, ProveedorClaveFirma>();
            services.AddScoped<IGeneradorToken, GeneradorToken>();
            services.AddScoped<ICuentaActual, CuentaActual>();
            //Filtros globales de propiedad del SiMaVehContext: que datos ve la cuenta del pedido.
            services.AddScoped<IAlcanceDatos, AlcanceDatosCuentaActual>();
            services.AddScoped<IVerificadorPropiedad, VerificadorPropiedad>();
            services.AddScoped<IAsignadorPropietario, AsignadorPropietario>();
            services.AddScoped<IValidadorSesion, ValidadorSesion>();
            services.AddScoped<IServicioCuentas, ServicioCuentas>();
            services.AddScoped<IServicioRefresco, ServicioRefresco>();
            services.AddScoped<IServicioSesion, ServicioSesion>();
            services.AddScoped<IInicializadorIdentidad, InicializadorIdentidad>();

            services
                .AddIdentityCore<Cuenta>(opciones =>
                {
                    opciones.User.RequireUniqueEmail = false;
                    opciones.Password.RequiredLength = 8;
                    opciones.Password.RequireDigit = true;
                    opciones.Password.RequireLowercase = true;
                    opciones.Password.RequireUppercase = false;
                    opciones.Password.RequireNonAlphanumeric = false;
                    opciones.Lockout.MaxFailedAccessAttempts = 5;
                    opciones.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddRoles<IdentityRole<long>>()
                .AddEntityFrameworkStores<SiMaVehIdentidadContext>()
                .AddSignInManager()
                .AddErrorDescriber<DescriptorErroresIdentidad>();

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();
            services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfiguradorJwtBearer>();
            services.AddScoped<EventosJwtBearer>();

            //Intentos de inicio de sesion por IP (AuthController.Login): 429 al superarlos.
            services.AddRateLimiter(opciones =>
            {
                opciones.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                opciones.AddPolicy<string, PoliticaLimiteLogin>(PoliticaLimiteLogin.Nombre);
            });

            //Todo requiere una cuenta autenticada, salvo lo marcado con [AllowAnonymous] (login, version, contrato).
            services.AddAuthorization(opciones => opciones.FallbackPolicy =
                new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme).RequireAuthenticatedUser().Build());

            return services;
        }
    }
}
