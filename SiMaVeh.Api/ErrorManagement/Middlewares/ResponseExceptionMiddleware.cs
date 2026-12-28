using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using SiMaVeh.Api.Constants;
using SiMaVeh.DataAccess.Model;
using System;
using System.Threading.Tasks;

namespace SiMaVeh.Api.ErrorManagement.Middlewares
{
    /// <summary>
    /// Manejo de las excepciones no controladas: las registra en el log y responde 500 con la lista de mensajes, en el
    /// formato de error de toda la API (["mensaje"], ver <see cref="ResultadoErrores"/>).
    /// </summary>
    /// <remarks>
    /// - Si el cliente corto el pedido, no es un error de la API: se registra como informacion y no se responde nada.
    /// - Si la respuesta ya empezo a enviarse, no se puede reemplazar: se registra y se relanza (el servidor corta la conexion).
    /// - Si un cambio no cumple las reglas del dominio al guardar (<see cref="ExcepcionCambioRechazado"/>: datos repetidos, o la
    ///   entidad que resulta de un $ref no es valida), es un error del pedido: responde 400 con sus mensajes.
    /// - Si la base rechaza el cambio por una clave foranea (por ejemplo, borrar una Marca que tiene grupos de modelo), es un
    ///   error del pedido: responde 409 con <see cref="MensajesApi.RegistroEnUso"/>.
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
            catch (ExcepcionCambioRechazado e)
            {
                logger.LogInformation("Cambio rechazado por las reglas del dominio: {Metodo} {Ruta}", context.Request.Method, context.Request.Path);

                context.Response.Clear();
                await ResultadoErrores.EscribirAsync(context, StatusCodes.Status400BadRequest, e.Errores);
            }
            catch (DbUpdateException e) when (EsViolacionDeClaveForanea(e))
            {
                logger.LogInformation("Cambio rechazado por una clave foranea ({Restriccion}): {Metodo} {Ruta}",
                    ((PostgresException)e.InnerException).ConstraintName, context.Request.Method, context.Request.Path);

                await ResponderAsync(context, StatusCodes.Status409Conflict, MensajesApi.RegistroEnUso);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error SiMaVeh: {Metodo} {Ruta}", context.Request.Method, context.Request.Path);

                await ResponderAsync(context, StatusCodes.Status500InternalServerError, MensajesApi.ErrorInesperado);
            }
        }

        private static bool EsViolacionDeClaveForanea(DbUpdateException e) =>
            e.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation };

        private static Task ResponderAsync(HttpContext context, int status, string mensaje)
        {
            context.Response.Clear();
            return ResultadoErrores.EscribirAsync(context, status, [mensaje]);
        }
    }
}
