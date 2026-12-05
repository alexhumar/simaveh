using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using System;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Configura la validacion de los tokens (esquema JwtBearer) a partir de <see cref="OpcionesJwt"/>.
    /// </summary>
    public class ConfiguradorJwtBearer(IOptions<OpcionesJwt> opciones, IProveedorClaveFirma claveFirma) : IConfigureNamedOptions<JwtBearerOptions>
    {
        /// <inheritdoc/>
        public void Configure(string name, JwtBearerOptions bearer)
        {
            if (name != JwtBearerDefaults.AuthenticationScheme)
            {
                return;
            }

            bearer.MapInboundClaims = false;
            bearer.EventsType = typeof(EventosJwtBearer);
            bearer.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = opciones.Value.Emisor,
                ValidAudience = opciones.Value.Audiencia,
                IssuerSigningKey = claveFirma.Clave,
                ValidateIssuerSigningKey = true,
                NameClaimType = JwtRegisteredClaimNames.Name,
                RoleClaimType = ClaimsSeguridad.Rol,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        }

        /// <inheritdoc/>
        public void Configure(JwtBearerOptions bearer) => Configure(Options.DefaultName, bearer);
    }
}
