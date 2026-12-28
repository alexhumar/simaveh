using FluentValidation;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Validators.Reglas;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorPeriodicidadMantenimiento. Los plazos son opcionales, pero cada uno cargado tiene que ser mayor que cero,
    /// y tiene que haber al menos uno (kilometros o algun plazo de tiempo). La periodicidad por defecto no lleva modelo.
    /// </summary>
    public class ValidadorPeriodicidadMantenimiento : AbstractValidator<PeriodicidadMantenimiento>
    {
        /// <summary>
        /// Mensaje cuando no se indica ningun plazo.
        /// </summary>
        public const string MensajeSinPlazos = "La periodicidad tiene que indicar kilometros o un plazo de tiempo (dias, meses o anios).";

        /// <summary>
        /// Mensaje cuando una periodicidad por defecto tiene modelo.
        /// </summary>
        public const string MensajeDefaultConModelo = "Una periodicidad por defecto vale para todos los modelos: no puede tener modelo.";

        /// <summary>
        /// Nombre con que se reporta el error de la regla "al menos un plazo".
        /// </summary>
        public const string PropiedadPlazos = "Plazos";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorPeriodicidadMantenimiento()
        {
            //Sin When: las comparaciones dan por valido un plazo sin valor. Sin condiciones, el contrato publica las reglas.
            RuleFor(x => x.Anios)
                .GreaterThan(0);
            RuleFor(x => x.Dias)
                .GreaterThan(0);
            RuleFor(x => x.Kilometros)
                .GreaterThan(0);
            RuleFor(x => x.Meses)
                .GreaterThan(0);
            RuleFor(x => x)
                .AlMenosUno(x => x.Kilometros, x => x.Dias, x => x.Meses, x => x.Anios)
                .OverridePropertyName(PropiedadPlazos)
                .WithMessage(MensajeSinPlazos);
            //El modelo se asigna por $ref: la API valida la entidad resultante tambien al asignarlo.
            RuleFor(x => x.ModeloVehiculo)
                .Null()
                .When(x => x.EsDefault)
                .WithMessage(MensajeDefaultConModelo);
        }
    }
}