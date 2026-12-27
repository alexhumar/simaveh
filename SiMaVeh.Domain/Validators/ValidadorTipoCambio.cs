using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorTipoCambio. El coeficiente dice cuantas unidades de la moneda de destino vale una de la de origen.
    /// </summary>
    /// <remarks>
    /// Las monedas se asignan por $ref, despues del alta: la regla de monedas distintas se controla cuando estan las dos
    /// (la API valida la entidad resultante al asignar cada una).
    /// </remarks>
    public class ValidadorTipoCambio : AbstractValidator<TipoCambio>
    {
        /// <summary>
        /// Mensaje cuando la moneda de destino es la misma que la de origen.
        /// </summary>
        public const string MensajeMonedasIguales = "La moneda de destino tiene que ser distinta de la de origen.";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorTipoCambio()
        {
            RuleFor(x => x.CoeficienteCambio)
                .GreaterThan(0);
            RuleFor(x => x.Fecha)
                .NotNull();
            RuleFor(x => x.MonedaDestino)
                .Must((tipoCambio, destino) => destino == null || tipoCambio.MonedaOrigen == null || !destino.Equals(tipoCambio.MonedaOrigen))
                .WithMessage(MensajeMonedasIguales);
        }
    }
}