using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorMoneda
    /// </summary>
    public class ValidadorMoneda : AbstractValidator<Moneda>
    {
        /// <summary>
        /// El Id de la moneda es su codigo ISO 4217: tres letras. La API lo recibe recortado y en mayusculas.
        /// </summary>
        public const string PatronCodigo = "^[A-Z]{3}$";

        /// <summary>
        /// Mensaje cuando el codigo de la moneda no tiene el formato ISO.
        /// </summary>
        public const string MensajeCodigo = "El código de la moneda tiene que tener tres letras (código ISO 4217, por ejemplo ARS).";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorMoneda()
        {
            RuleFor(x => x.Id)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .NotEqual(string.Empty)
                .Matches(PatronCodigo)
                .WithMessage(MensajeCodigo);
            RuleFor(x => x.Nombre)
                .NotNull()
                .NotEqual(string.Empty);
        }
    }
}