using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Security.Cryptography;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Registro de la autenticacion (ASP.NET Identity + JWT) y la autorizacion. Lo usan Startup y el host de pruebas,
    /// asi los tests ejercitan la misma configuracion.
    /// </summary>
    /// <remarks>
    /// El almacen de Identity (<see cref="SiMaVehIdentidadContext"/>) se registra aparte: MySQL en Startup, InMemory en tests.
    /// </remarks>
    public static class ConfiguracionSeguridad
    {
        /// <summary>
        /// Claim con los roles de la cuenta.
        /// </summary>
        public const string ClaimRol = "role";

        /// <summary>
        /// Largo minimo de la clave de firma de los tokens.
        /// </summary>
        public const int LargoMinimoClave = 32;

        //Clave efimera para desarrollo cuando no se configuro Jwt:Clave (los tokens dejan de valer al reiniciar).
        private static readonly Lazy<string> ClaveEfimera = new(() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));

        /// <summary>
        /// Registra Identity, la autenticacion JWT, la politica por defecto (cuenta autenticada) y los servicios de seguridad.
        /// </summary>
        public static IServiceCollection AgregarSeguridad(this IServiceCollection services, IConfiguration configuration, IHostEnvironment entorno)
        {
            services.Configure<OpcionesAdministradorInicial>(configuration.GetSection(OpcionesAdministradorInicial.Seccion));
            services.Configure<OpcionesJwt>(configuration.GetSection(OpcionesJwt.Seccion));
            services.PostConfigure<OpcionesJwt>(opciones => ValidarClave(opciones, entorno));

            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<IPoliticaAccesoEntidades, PoliticaAccesoEntidades>();
            services.AddScoped<IGeneradorToken, GeneradorToken>();
            services.AddScoped<InicializadorIdentidad>();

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
            services
                .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<OpcionesJwt>>((bearer, jwt) =>
                {
                    bearer.MapInboundClaims = false;
                    bearer.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidIssuer = jwt.Value.Emisor,
                        ValidAudience = jwt.Value.Audiencia,
                        IssuerSigningKey = GeneradorToken.ClaveDeFirma(jwt.Value),
                        ValidateIssuerSigningKey = true,
                        NameClaimType = JwtRegisteredClaimNames.Name,
                        RoleClaimType = ClaimRol,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };
                });

            //Todo requiere una cuenta autenticada, salvo lo marcado con [AllowAnonymous] (login, version, contrato).
            services.AddAuthorization(opciones => opciones.FallbackPolicy =
                new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme).RequireAuthenticatedUser().Build());

            return services;
        }

        /// <summary>
        /// Agrega el filtro que aplica la matriz de acceso por entity set a los controllers OData.
        /// </summary>
        public static void AgregarFiltrosSeguridad(this MvcOptions opciones) => opciones.Filters.Add<FiltroAccesoEntidades>();

        private static void ValidarClave(OpcionesJwt opciones, IHostEnvironment entorno)
        {
            if (string.IsNullOrWhiteSpace(opciones.Clave))
            {
                if (!entorno.IsDevelopment())
                {
                    throw new InvalidOperationException(
                        $"Falta la clave de firma de los tokens: configurar '{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}' (user-secrets o variable de entorno).");
                }
                opciones.Clave = ClaveEfimera.Value;
            }

            if (opciones.Clave.Length < LargoMinimoClave)
            {
                throw new InvalidOperationException(
                    $"La clave '{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}' debe tener al menos {LargoMinimoClave} caracteres.");
            }
        }
    }
}
