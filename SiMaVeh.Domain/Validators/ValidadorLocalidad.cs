using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorLocalidad
    /// </summary>
    public class ValidadorLocalidad : AbstractValidator<Localidad>
    {
        /// <summary>
        /// Codigo postal: vacio (es opcional), CPA argentino (A1234ABC) o codigo de 4 o 5 digitos (Argentina antes del
        /// CPA, Uruguay). La API lo recibe recortado y en mayusculas.
        /// </summary>
        public const string PatronCPA = "^([A-Z][0-9]{4}[A-Z]{3}|[0-9]{4,5})?$";

        /// <summary>
        /// Mensaje cuando el codigo postal no tiene un formato aceptado.
        /// </summary>
        public const string MensajeCPA = "El código postal tiene que ser un CPA (A1234ABC) o tener 4 o 5 dígitos.";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorLocalidad()
        {
            RuleFor(x => x.Nombre)
                .NotNull()
                .NotEqual(string.Empty);
            //Opcional: las localidades iniciales no tienen codigo postal.
            RuleFor(x => x.CPA)
                .Matches(PatronCPA)
                .WithMessage(MensajeCPA);
            // RuleFor(x => x.Partido)
            //     .NotNull();
        }
    }
}