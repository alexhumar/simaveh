using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Emite los tokens JWT de acceso.
    /// </summary>
    public class GeneradorToken(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorToken
    {
        /// <summary>
        /// Claim con el Id del Usuario del dominio vinculado a la cuenta.
        /// </summary>
        public const string ClaimUsuarioId = "usuario_id";

        private readonly OpcionesJwt opciones = opciones.Value;
        private readonly TimeProvider reloj = reloj;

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
                claims.Add(new(ClaimUsuarioId, usuarioId.ToString()));
            }
            foreach (var rol in roles)
            {
                claims.Add(new(ConfiguracionSeguridad.ClaimRol, rol));
            }

            var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Issuer = opciones.Emisor,
                Audience = opciones.Audiencia,
                Subject = new ClaimsIdentity(claims),
                IssuedAt = ahora.UtcDateTime,
                NotBefore = ahora.UtcDateTime,
                Expires = expira.UtcDateTime,
                SigningCredentials = new SigningCredentials(ClaveDeFirma(opciones), SecurityAlgorithms.HmacSha256)
            });

            return new TokenEmitido(token, expira);
        }

        /// <summary>
        /// Clave simetrica a partir de la configuracion.
        /// </summary>
        public static SymmetricSecurityKey ClaveDeFirma(OpcionesJwt opciones) => new(Encoding.UTF8.GetBytes(opciones.Clave));
    }
}
