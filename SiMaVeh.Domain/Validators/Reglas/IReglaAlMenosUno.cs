using System.Collections.Generic;

namespace SiMaVeh.Domain.Validators.Reglas
{
    /// <summary>
    /// Regla entre campos: al menos una de las propiedades tiene que tener valor.
    /// </summary>
    /// <remarks>
    /// Declara sus propiedades para que el contrato OpenAPI la publique (extension x-simaveh-al-menos-uno).
    /// </remarks>
    public interface IReglaAlMenosUno
    {
        /// <summary>
        /// Propiedades de la regla, en el orden en que se declararon.
        /// </summary>
        IReadOnlyList<string> Propiedades { get; }
    }
}
