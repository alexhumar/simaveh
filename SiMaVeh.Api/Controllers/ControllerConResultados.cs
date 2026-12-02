using Microsoft.AspNetCore.Mvc;
using SiMaVeh.Api.Utils;
using System;

namespace SiMaVeh.Api.Controllers
{
    /// <summary>
    /// Base de los controllers que delegan en servicios que devuelven <see cref="ResultadoOperacion"/>: traduce el
    /// estado a la respuesta HTTP. Los errores se devuelven como lista de mensajes, igual que la validacion de entidades.
    /// </summary>
    public abstract class ControllerConResultados : ControllerBase
    {
        /// <summary>
        /// Responde segun el estado; si se completo, con <paramref name="exito"/>.
        /// </summary>
        protected IActionResult Responder(ResultadoOperacion resultado, Func<IActionResult> exito) => resultado.Estado switch
        {
            EstadoOperacion.Ok => exito(),
            EstadoOperacion.NoEncontrada => NotFound(),
            EstadoOperacion.Invalida => BadRequest(resultado.Errores),
            EstadoOperacion.NoAutenticada => resultado.Errores.Count > 0 ? Unauthorized(resultado.Errores) : Unauthorized(),
            _ => throw new ArgumentOutOfRangeException(nameof(resultado), resultado.Estado, "Estado de operacion desconocido.")
        };

        /// <summary>
        /// Responde segun el estado; si se completo, 200 con el valor.
        /// </summary>
        protected IActionResult Responder<T>(ResultadoOperacion<T> resultado) => Responder(resultado, () => Ok(resultado.Valor));
    }
}
