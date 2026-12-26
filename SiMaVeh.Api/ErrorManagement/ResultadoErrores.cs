using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;

namespace SiMaVeh.Api.ErrorManagement
{
    /// <summary>
    /// Respuesta de error de la API: una lista JSON de mensajes (["mensaje", ...]), con cualquier codigo de estado.
    /// </summary>
    /// <remarks>
    /// Es el formato de todos los errores con mensajes (400, 409, 500), en las rutas OData y fuera de ellas. Se escribe
    /// con System.Text.Json y no con el formateador de OData, que envolveria la lista en { "@odata.context", "value" }.
    /// </remarks>
    /// <param name="status">Codigo de estado.</param>
    /// <param name="mensajes">Mensajes de error.</param>
    public class ResultadoErrores(int status, IEnumerable<string> mensajes) : IActionResult
    {
        //Las tildes van sin escapar, como en el resto de las respuestas JSON de la API.
        private static readonly JsonSerializerOptions Opciones = new(JsonSerializerDefaults.Web)
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// Codigo de estado.
        /// </summary>
        public int Status { get; } = status;

        /// <summary>
        /// Mensajes de error.
        /// </summary>
        public IReadOnlyList<string> Mensajes { get; } = [.. mensajes];

        /// <inheritdoc/>
        public Task ExecuteResultAsync(ActionContext context) => EscribirAsync(context.HttpContext, Status, Mensajes);

        /// <summary>
        /// Escribe la lista de mensajes como respuesta (tambien desde un middleware, fuera de MVC).
        /// </summary>
        /// <param name="contexto"></param>
        /// <param name="status"></param>
        /// <param name="mensajes"></param>
        public static Task EscribirAsync(HttpContext contexto, int status, IEnumerable<string> mensajes)
        {
            contexto.Response.StatusCode = status;
            return contexto.Response.WriteAsJsonAsync(mensajes, Opciones);
        }
    }
}
