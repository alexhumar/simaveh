using FluentValidation;
using SiMaVeh.Domain.Models;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorVehiculo
    /// </summary>
    public class ValidadorVehiculo : AbstractValidator<Vehiculo>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorVehiculo()
        {
            RuleFor(x => x.AnioFabricacion)
                .GreaterThan(1890);
            RuleFor(x => x.Kilometraje)
                .GreaterThanOrEqualTo(0);
            //Como en el resto de los validadores, las referencias a otras entidades no se exigen al crear: la API las
            //asigna despues del alta ($ref). El dueno igual queda garantizado: si crea un Usuario, la API lo asigna sola.
            // RuleFor(x => x.ModeloVehiculo)
            //     .NotNull();
            // RuleFor(x => x.Usuario)
            //     .NotNull();
        }
    }
}