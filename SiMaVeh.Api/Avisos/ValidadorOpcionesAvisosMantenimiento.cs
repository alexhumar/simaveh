using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace SiMaVeh.Api.Avisos
{
    /// <summary>
    /// Valida <see cref="OpcionesAvisosMantenimiento"/>. Se registra con ValidateOnStart: con una configuracion invalida la API no arranca.
    /// </summary>
    public class ValidadorOpcionesAvisosMantenimiento : IValidateOptions<OpcionesAvisosMantenimiento>
    {
        /// <inheritdoc/>
        public ValidateOptionsResult Validate(string name, OpcionesAvisosMantenimiento opciones)
        {
            var errores = new List<string>();

            if (opciones.KilometrosAnticipacion < 0)
            {
                errores.Add($"'{OpcionesAvisosMantenimiento.Seccion}:{nameof(OpcionesAvisosMantenimiento.KilometrosAnticipacion)}' no puede ser negativo.");
            }

            if (opciones.DiasAnticipacion < 0)
            {
                errores.Add($"'{OpcionesAvisosMantenimiento.Seccion}:{nameof(OpcionesAvisosMantenimiento.DiasAnticipacion)}' no puede ser negativo.");
            }

            return errores.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errores);
        }
    }
}
