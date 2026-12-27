using FluentValidation;
using SiMaVeh.Domain.Models;
using System;
using TiposDocumento = SiMaVeh.Domain.DataSeed.Constants.TiposDocumento.TipoDocumento;

namespace SiMaVeh.Domain.Validators
{
    /// <summary>
    /// ValidadorPersona
    /// </summary>
    public class ValidadorPersona : AbstractValidator<Persona>
    {
        /// <summary>
        /// Numero de DNI: 7 u 8 digitos, sin puntos. Los demas tipos de documento no tienen formato.
        /// </summary>
        public const string PatronDni = "^[0-9]{7,8}$";

        /// <summary>
        /// Mensaje cuando un DNI no tiene el formato.
        /// </summary>
        public const string MensajeDni = "El número de DNI tiene que tener 7 u 8 dígitos, sin puntos.";

        /// <summary>
        /// Constructor
        /// </summary>
        public ValidadorPersona()
        {
            RuleFor(x => x.Apellido)
                .NotNull()
                .NotEqual(string.Empty);
            RuleFor(x => x.Nombre)
                .NotNull()
                .NotEqual(string.Empty);
            RuleFor(x => x.NumeroDocumento)
                .NotNull()
                .NotEqual(string.Empty);
            //El formato depende del tipo: solo se controla cuando la persona ya tiene el tipo de documento (al editarla).
            //Es una regla condicional, asi que el contrato no la publica.
            When(x => EsDni(x.TipoDocumento), () =>
                RuleFor(x => x.NumeroDocumento)
                    .Matches(PatronDni)
                    .When(x => !string.IsNullOrEmpty(x.NumeroDocumento))
                    .WithMessage(MensajeDni));
            // RuleFor(x => x.TipoDocumento)
            //     .NotNull();
            // RuleFor(x => x.Telefonos)
            //     .Must(x => x.Count > 0);
        }

        private static bool EsDni(TipoDocumento tipo) =>
            string.Equals(tipo?.Nombre?.Trim(), TiposDocumento.DNI, StringComparison.OrdinalIgnoreCase);
    }
}