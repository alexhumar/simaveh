using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Valida <see cref="OpcionesLimiteLogin"/>. Se registra con ValidateOnStart: con una configuracion invalida la API no arranca.
    /// </summary>
    public class ValidadorOpcionesLimiteLogin : IValidateOptions<OpcionesLimiteLogin>
    {
        /// <inheritdoc/>
        public ValidateOptionsResult Validate(string name, OpcionesLimiteLogin opciones)
        {
            var errores = new List<string>();

            if (opciones.Intentos <= 0)
            {
                errores.Add($"'{OpcionesLimiteLogin.Seccion}:{nameof(OpcionesLimiteLogin.Intentos)}' debe ser mayor que cero.");
            }

            if (opciones.VentanaSegundos <= 0)
            {
                errores.Add($"'{OpcionesLimiteLogin.Seccion}:{nameof(OpcionesLimiteLogin.VentanaSegundos)}' debe ser mayor que cero.");
            }

            return errores.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errores);
        }
    }
}
