using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using System;

namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Politica CORS por defecto a partir de <see cref="OpcionesCors"/>: los origenes configurados, con cualquier metodo y
    /// encabezado (la sesion viaja en el encabezado Authorization, sin cookies).
    /// </summary>
    /// <remarks>
    /// Expone Retry-After, para que el front lea la espera del 429 del login. La respuesta a la consulta previa
    /// (preflight) se guarda una hora en el navegador.
    /// </remarks>
    public class ConfiguradorCors(IOptions<OpcionesCors> cors) : IConfigureOptions<CorsOptions>
    {
        private static readonly TimeSpan VigenciaPreflight = TimeSpan.FromHours(1);

        /// <inheritdoc/>
        public void Configure(CorsOptions options) =>
            options.AddDefaultPolicy(politica => politica
                .WithOrigins(cors.Value.Origenes)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .WithExposedHeaders(HeaderNames.RetryAfter)
                .SetPreflightMaxAge(VigenciaPreflight));
    }
}
