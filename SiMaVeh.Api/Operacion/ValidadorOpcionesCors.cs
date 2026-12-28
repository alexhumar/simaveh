using Microsoft.Extensions.Options;
using System;
using System.Linq;

namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Valida <see cref="OpcionesCors"/>. Se registra con ValidateOnStart: con un origen invalido la API no arranca.
    /// </summary>
    /// <remarks>
    /// El navegador manda el origen sin barra final ni ruta, y CORS lo compara como texto: un origen con barra o con ruta
    /// nunca coincidiria. Tampoco se acepta "*": la API exige sesion y los origenes se nombran uno por uno.
    /// </remarks>
    public class ValidadorOpcionesCors : IValidateOptions<OpcionesCors>
    {
        /// <inheritdoc/>
        public ValidateOptionsResult Validate(string name, OpcionesCors opciones)
        {
            var errores = opciones.Origenes
                .Where(origen => !EsOrigen(origen))
                .Select(origen => $"'{OpcionesCors.Seccion}:{nameof(OpcionesCors.Origenes)}' tiene un origen invalido: '{origen}'. " +
                    "Tiene que ser esquema (http o https), host y puerto opcional, sin barra final ni ruta (ej. https://simaveh.ejemplo.com).")
                .ToList();

            return errores.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errores);
        }

        private static bool EsOrigen(string origen) =>
            Uri.TryCreate(origen, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && string.Equals(origen, uri.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase);
    }
}
