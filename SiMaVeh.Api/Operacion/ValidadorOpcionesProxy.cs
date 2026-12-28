using Microsoft.Extensions.Options;
using System.Linq;
using System.Net;

namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Valida <see cref="OpcionesProxy"/>. Se registra con ValidateOnStart: con una direccion o red invalida la API no arranca.
    /// </summary>
    public class ValidadorOpcionesProxy : IValidateOptions<OpcionesProxy>
    {
        /// <inheritdoc/>
        public ValidateOptionsResult Validate(string name, OpcionesProxy opciones)
        {
            var errores = opciones.Conocidos
                .Where(ip => !IPAddress.TryParse(ip, out _))
                .Select(ip => $"'{OpcionesProxy.Seccion}:{nameof(OpcionesProxy.Conocidos)}' tiene una direccion IP invalida: '{ip}'.")
                .Concat(opciones.Redes
                    .Where(red => !IPNetwork.TryParse(red, out _))
                    .Select(red => $"'{OpcionesProxy.Seccion}:{nameof(OpcionesProxy.Redes)}' tiene una red invalida: '{red}' (ej. 10.0.0.0/8)."))
                .ToList();

            return errores.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errores);
        }
    }
}
