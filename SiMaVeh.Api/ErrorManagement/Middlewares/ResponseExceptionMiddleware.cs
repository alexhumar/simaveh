using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SiMaVeh.Api.Constants;
using System;
using System.Threading.Tasks;

namespace SiMaVeh.Api.ErrorManagement.Middlewares
{
    /// <summary>
    /// Manejo de las excepciones no controladas: las registra en el log y responde 500 con la lista de mensajes, en el
    /// mismo formato que los errores de validacion de /auth (["mensaje"]).
    /// </summary>
    /// <remarks>
    /// - Si el cliente corto el pedido, no es un error de la API: se registra como informacion y no se responde nada.
    /// - Si la respuesta ya empezo a enviarse, no se puede reemplazar: se registra y se relanza (el servidor corta la conexion).
    /// </remarks>
    public class ResponseExceptionMiddleware(RequestDelegate next,
        ILogger<ResponseExceptionMiddleware> logger)
    {
        private readonly RequestDelegate next = next;
        private readonly ILogger logger = logger;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                logger.LogInformation("Pedido cancelado por el cliente: {Metodo} {Ruta}", context.Request.Method, context.Request.Path);
            }
            catch (Exception e) when (context.Response.HasStarted)
            {
                logger.LogError(e, "Error SiMaVeh con la respuesta ya iniciada: {Metodo} {Ruta}", context.Request.Method, context.Request.Path);
                throw;
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error SiMaVeh: {Metodo} {Ruta}", context.Request.Method, context.Request.Path);

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new[] { MensajesApi.ErrorInesperado });
            }
        }
    }
}
