using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// Valida el cuerpo de cada pedido con el <see cref="IValidator{T}"/> registrado para su tipo, si hay uno.
    /// </summary>
    /// <remarks>
    /// Se registra como filtro global. Los errores quedan en ModelState y los responde la accion (400), igual que los de
    /// formato del cuerpo. Un cuerpo que no se pudo leer llega como null y no se valida: ya tiene su error.
    /// El cuerpo de un PATCH es un Delta, sin validador: GenericController valida la entidad resultante con
    /// <see cref="Interfaces.IValidadorEntidades"/>.
    /// </remarks>
    public class FiltroValidacion(IServiceProvider servicios) : IAsyncActionFilter
    {
        /// <inheritdoc/>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            foreach (var parametro in context.ActionDescriptor.Parameters.Where(p => p.BindingInfo?.BindingSource == BindingSource.Body))
            {
                if (context.ActionArguments.TryGetValue(parametro.Name, out var cuerpo) && cuerpo != null
                    && servicios.GetService(typeof(IValidator<>).MakeGenericType(parametro.ParameterType)) is IValidator validador)
                {
                    var resultado = await validador.ValidateAsync(new ValidationContext<object>(cuerpo), context.HttpContext.RequestAborted);
                    foreach (var error in resultado.Errors)
                    {
                        context.ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                    }
                }
            }

            await next();
        }
    }
}
