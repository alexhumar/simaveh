using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorAutomovil
    /// </summary>
    public class ValidadorAutomovil : AbstractValidator<Automovil>
    {
        /// <summary>
        /// Formatos de patente aceptados: argentino viejo (AAA123), Mercosur (AA123BB) y uruguayo (ABC1234).
        /// La API la recibe recortada y en mayusculas.
        /// </summary>
        public const string PatronPatente = "^([A-Z]{3}[0-9]{3}|[A-Z]{2}[0-9]{3}[A-Z]{2}|[A-Z]{3}[0-9]{4})$";

        /// <summary>
        /// Mensaje cuando la patente no tiene un formato aceptado.
        /// </summary>
        public const string MensajePatente = "La patente tiene que tener el formato AAA123, AA123BB o ABC1234.";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorAutomovil()
        {
            Include(new ValidadorVehiculo());

            //El resto de las properties son nullables
            RuleFor(x => x.NumeroChasis)
                .NotNull()
                .NotEqual(string.Empty);
            //Cascade(Stop): una patente vacia informa solo que falta, no tambien el formato.
            RuleFor(x => x.Patente)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .NotEqual(string.Empty)
                .Matches(PatronPatente)
                .WithMessage(MensajePatente);
        }
    }
}