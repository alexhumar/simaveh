using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Valida <see cref="OpcionesJwt"/>. Se registra con ValidateOnStart: con una configuracion invalida la API no arranca.
    /// </summary>
    public class ValidadorOpcionesJwt : IValidateOptions<OpcionesJwt>
    {
        /// <inheritdoc/>
        public ValidateOptionsResult Validate(string name, OpcionesJwt opciones)
        {
            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(opciones.Clave))
            {
                errores.Add($"Falta la clave de firma de los tokens: configurar '{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}' (user-secrets o variable de entorno).");
            }
            else if (opciones.Clave.Length < OpcionesJwt.LargoMinimoClave)
            {
                errores.Add($"La clave '{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}' debe tener al menos {OpcionesJwt.LargoMinimoClave} caracteres.");
            }

            if (opciones.MinutosExpiracion <= 0)
            {
                errores.Add($"'{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.MinutosExpiracion)}' debe ser mayor que cero.");
            }

            if (opciones.DiasRefresco <= 0)
            {
                errores.Add($"'{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.DiasRefresco)}' debe ser mayor que cero.");
            }

            if (string.IsNullOrWhiteSpace(opciones.Emisor) || string.IsNullOrWhiteSpace(opciones.Audiencia))
            {
                errores.Add($"'{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Emisor)}' y '{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Audiencia)}' son obligatorios.");
            }

            return errores.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errores);
        }
    }
}
