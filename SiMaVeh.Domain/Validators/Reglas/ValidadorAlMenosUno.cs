using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace SiMaVeh.Domain.Validators.Reglas
{
    /// <summary>
    /// Valida que al menos una de las propiedades indicadas tenga valor (no sea null).
    /// </summary>
    /// <typeparam name="T">Entidad validada.</typeparam>
    public class ValidadorAlMenosUno<T> : PropertyValidator<T, T>, IReglaAlMenosUno
    {
        private readonly Func<T, object>[] valores;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="propiedades">Propiedades de la entidad (ej. x => x.Kilometros).</param>
        public ValidadorAlMenosUno(params Expression<Func<T, object>>[] propiedades)
        {
            if (propiedades.Length < 2)
            {
                throw new ArgumentException("La regla necesita al menos dos propiedades.", nameof(propiedades));
            }

            Propiedades = [.. propiedades.Select(NombreDe)];
            valores = [.. propiedades.Select(p => p.Compile())];
        }

        /// <inheritdoc/>
        public IReadOnlyList<string> Propiedades { get; }

        /// <inheritdoc/>
        public override string Name => "ValidadorAlMenosUno";

        /// <inheritdoc/>
        public override bool IsValid(ValidationContext<T> context, T value) =>
            value == null || valores.Any(v => v(value) != null);

        /// <inheritdoc/>
        protected override string GetDefaultMessageTemplate(string errorCode) =>
            $"Hay que indicar al menos uno de estos datos: {string.Join(", ", Propiedades)}.";

        private static string NombreDe(Expression<Func<T, object>> propiedad)
        {
            var cuerpo = propiedad.Body is UnaryExpression { NodeType: ExpressionType.Convert } conversion ? conversion.Operand : propiedad.Body;

            return cuerpo is MemberExpression { Expression: ParameterExpression } miembro
                ? miembro.Member.Name
                : throw new ArgumentException($"{propiedad} no es una propiedad de {typeof(T).Name}.", nameof(propiedad));
        }
    }

    /// <summary>
    /// Reglas propias para los validadores del dominio.
    /// </summary>
    public static class ExtensionesReglas
    {
        /// <summary>
        /// Al menos una de las propiedades tiene que tener valor. Se usa sobre la entidad: RuleFor(x => x).AlMenosUno(...).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="regla"></param>
        /// <param name="propiedades"></param>
        /// <returns></returns>
        public static IRuleBuilderOptions<T, T> AlMenosUno<T>(this IRuleBuilder<T, T> regla, params Expression<Func<T, object>>[] propiedades) =>
            regla.SetValidator(new ValidadorAlMenosUno<T>(propiedades));
    }
}
