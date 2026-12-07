using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorPeriodicidadMantenimiento. Los plazos son opcionales, pero cada uno cargado tiene que ser mayor que cero,
    /// y tiene que haber al menos uno (kilometros o algun plazo de tiempo).
    /// </summary>
    public class ValidadorPeriodicidadMantenimiento : AbstractValidator<PeriodicidadMantenimiento>
    {
        /// <summary>
        /// Mensaje cuando no se indica ningun plazo.
        /// </summary>
        public const string MensajeSinPlazos = "La periodicidad tiene que indicar kilometros o un plazo de tiempo (dias, meses o anios).";

        /// <summary>
        /// Nombre con que se reporta el error de la regla "al menos un plazo".
        /// </summary>
        public const string PropiedadPlazos = "Plazos";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorPeriodicidadMantenimiento()
        {
            RuleFor(x => x.Anios)
                .GreaterThan(0)
                .When(x => x.Anios.HasValue);
            RuleFor(x => x.Dias)
                .GreaterThan(0)
                .When(x => x.Dias.HasValue);
            RuleFor(x => x.Kilometros)
                .GreaterThan(0)
                .When(x => x.Kilometros.HasValue);
            RuleFor(x => x.Meses)
                .GreaterThan(0)
                .When(x => x.Meses.HasValue);
            RuleFor(x => x)
                .Must(x => x.Kilometros.HasValue || x.Dias.HasValue || x.Meses.HasValue || x.Anios.HasValue)
                .OverridePropertyName(PropiedadPlazos)
                .WithMessage(MensajeSinPlazos);
            // RuleFor(x => x.ModeloVehiculo)
            //     .NotNull();
            // RuleFor(x => x.TargetMantenimiento)
            //     .NotNull();
        }
    }
}