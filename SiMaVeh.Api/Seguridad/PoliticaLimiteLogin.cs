using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Constants;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Politica del limitador de pedidos para el inicio de sesion: ventana fija por direccion IP, segun
    /// <see cref="OpcionesLimiteLogin"/>. Al superarla responde 429 con la lista de mensajes y el encabezado Retry-After.
    /// </summary>
    /// <remarks>
    /// Se aplica con [EnableRateLimiting(<see cref="Nombre"/>)] en AuthController.Login. Los pedidos sin IP conocida
    /// (por ejemplo, el host de pruebas) comparten una misma particion.
    /// </remarks>
    public class PoliticaLimiteLogin(IOptions<OpcionesLimiteLogin> opciones) : IRateLimiterPolicy<string>
    {
        /// <summary>
        /// Nombre de la politica.
        /// </summary>
        public const string Nombre = "limite-login";

        private readonly OpcionesLimiteLogin opciones = opciones.Value;

        /// <inheritdoc/>
        public Func<OnRejectedContext, CancellationToken, ValueTask> OnRejected => RechazarAsync;

        /// <inheritdoc/>
        public RateLimitPartition<string> GetPartition(HttpContext httpContext) =>
            RateLimitPartition.GetFixedWindowLimiter(
                httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = opciones.Intentos,
                    Window = TimeSpan.FromSeconds(opciones.VentanaSegundos),
                    QueueLimit = 0
                });

        private static async ValueTask RechazarAsync(OnRejectedContext contexto, CancellationToken cancelacion)
        {
            if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var espera))
            {
                contexto.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(espera.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
            }

            await contexto.HttpContext.Response.WriteAsJsonAsync(new[] { MensajesSeguridad.DemasiadosIntentos }, cancelacion);
        }
    }
}
