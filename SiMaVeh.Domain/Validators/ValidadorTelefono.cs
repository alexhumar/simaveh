using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorTelefono
    /// </summary>
    public class ValidadorTelefono : AbstractValidator<Telefono>
    {
        /// <summary>
        /// Numero de telefono: digitos, con un + opcional al principio y espacios o guiones como separadores.
        /// </summary>
        public const string PatronNumero = "^\\+?[0-9]+([ -][0-9]+)*$";

        /// <summary>
        /// Largo maximo del numero de telefono.
        /// </summary>
        public const int LargoMaximoNumero = 20;

        /// <summary>
        /// Mensaje cuando el numero de telefono no tiene el formato.
        /// </summary>
        public const string MensajeNumero = "El teléfono solo puede tener dígitos, un + al principio y espacios o guiones entre los números.";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorTelefono()
        {
            RuleFor(x => x.Numero)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .NotEqual(string.Empty)
                .MaximumLength(LargoMaximoNumero)
                .Matches(PatronNumero)
                .WithMessage(MensajeNumero);
            // RuleFor(x => x.Persona)
            //     .NotNull();
            // RuleFor(x => x.TipoTelefono)
            //     .NotNull();
        }
    }
}