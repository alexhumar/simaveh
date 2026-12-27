using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SiMaVeh.Api.Utils.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Utils
{
    /// <summary>
    /// Valida una entidad con el <see cref="IValidator{T}"/> registrado para su tipo (ver <see cref="IValidadorEntidades"/>).
    /// </summary>
    /// <remarks>
    /// Se resuelve el validador del tipo exacto, sin recorrer las navegaciones: con los proxies de lazy loading,
    /// el validador de MVC (TryValidateModel) cargaria el grafo entero.
    /// </remarks>
    public class ValidadorEntidades(IServiceProvider servicios) : IValidadorEntidades
    {
        /// <inheritdoc/>
        public async Task<IReadOnlyList<string>> ValidarAsync<TBe>(TBe entidad)
        {
            var validador = servicios.GetService<IValidator<TBe>>();
            if (validador == null)
            {
                return [];
            }

            var resultado = await validador.ValidateAsync(entidad);
            return [.. resultado.Errors.Select(e => e.ErrorMessage)];
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<string>> ValidarSegunTipoAsync(object entidad)
        {
            ArgumentNullException.ThrowIfNull(entidad);

            //El tipo del proxy de lazy loading no tiene validador: se sube por la jerarquia hasta encontrar uno.
            for (var tipo = entidad.GetType(); tipo != null && tipo != typeof(object); tipo = tipo.BaseType)
            {
                if (servicios.GetService(typeof(IValidator<>).MakeGenericType(tipo)) is IValidator validador)
                {
                    var resultado = await validador.ValidateAsync(new ValidationContext<object>(entidad));
                    return [.. resultado.Errors.Select(e => e.ErrorMessage)];
                }
            }

            return [];
        }
    }
}
