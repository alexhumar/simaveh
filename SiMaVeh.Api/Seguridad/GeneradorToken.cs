using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Emite los tokens JWT de acceso.
    /// </summary>
    public class GeneradorToken(IOptions<OpcionesJwt> opciones, IProveedorClaveFirma claveFirma, TimeProvider reloj) : IGeneradorToken
    {
        private readonly OpcionesJwt opciones = opciones.Value;

        /// <inheritdoc/>
        public TokenEmitido Generar(Cuenta cuenta, IEnumerable<string> roles)
        {
            var ahora = reloj.GetUtcNow();
            var expira = ahora.AddMinutes(opciones.MinutosExpiracion);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, cuenta.Id.ToString()),
                new(JwtRegisteredClaimNames.Name, cuenta.UserName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            if (!string.IsNullOrEmpty(cuenta.Email))
            {
                claims.Add(new(JwtRegisteredClaimNames.Email, cuenta.Email));
            }
            if (cuenta.UsuarioId is long usuarioId)
            {
                claims.Add(new(ClaimsSeguridad.UsuarioId, usuarioId.ToString()));
            }
            if (!string.IsNullOrEmpty(cuenta.SecurityStamp))
            {
                claims.Add(new(ClaimsSeguridad.SelloSeguridad, cuenta.SecurityStamp));
            }
            foreach (var rol in roles)
            {
                claims.Add(new(ClaimsSeguridad.Rol, rol));
            }

            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = opciones.Emisor,
                Audience = opciones.Audiencia,
                Subject = new ClaimsIdentity(claims),
                IssuedAt = ahora.UtcDateTime,
                NotBefore = ahora.UtcDateTime,
                Expires = expira.UtcDateTime,
                SigningCredentials = new SigningCredentials(claveFirma.Clave, SecurityAlgorithms.HmacSha256)
            });

            return new TokenEmitido(token, expira);
        }
    }
}
