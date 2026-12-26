using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.OData;
using SiMaVeh.Api.Constants;
using System.Collections.Generic;
using System.Linq;

namespace SiMaVeh.Api.ErrorManagement
{
    /// <summary>
    /// Da a todo 400 el formato de error de la API: una lista de mensajes (<see cref="ResultadoErrores"/>).
    /// </summary>
    /// <remarks>
    /// Se registra como filtro global y corre aunque otro filtro corte el pedido (IAlwaysRunResultFilter). Convierte:
    /// <list type="bullet">
    /// <item>Una lista de mensajes de una accion OData, que el formateador de OData publicaria como { "value": [...] }.</item>
    /// <item>El error de una opcion de consulta invalida ($filter, $top, ...) de [EnableQuery]: queda solo su mensaje,
    /// sin el detalle interno (tipo de excepcion y stack trace). Lo mismo con un ODataError.</item>
    /// <item>Un 400 sin cuerpo u otro formato: <see cref="MensajesApi.PedidoInvalido"/>.</item>
    /// </list>
    /// </remarks>
    public class FiltroFormatoErrores : IAlwaysRunResultFilter
    {
        /// <summary>
        /// Clave del mensaje en el error de [EnableQuery] (el resto es detalle interno).
        /// </summary>
        private const string ClaveMensaje = "Message";

        /// <inheritdoc/>
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ResultadoErrores || context.Result is not IStatusCodeActionResult { StatusCode: StatusCodes.Status400BadRequest })
            {
                return;
            }

            var mensajes = (context.Result switch
            {
                ObjectResult { Value: IEnumerable<string> lista } => lista,
                ObjectResult { Value: string mensaje } => [mensaje],
                ObjectResult { Value: SerializableError error } when error.TryGetValue(ClaveMensaje, out var m) && m is string mensaje => [mensaje],
                ObjectResult { Value: ODataError error } => [error.Message],
                ObjectResult { Value: ValidationProblemDetails problema } => problema.Errors.SelectMany(e => e.Value),
                _ => []
            }).Where(m => !string.IsNullOrWhiteSpace(m)).ToList();

            context.Result = new ResultadoErrores(StatusCodes.Status400BadRequest, mensajes.Count > 0 ? mensajes : [MensajesApi.PedidoInvalido]);
        }

        /// <inheritdoc/>
        public void OnResultExecuted(ResultExecutedContext context)
        {
        }
    }
}
