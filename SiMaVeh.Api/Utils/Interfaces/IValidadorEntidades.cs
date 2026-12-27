using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Utils.Interfaces
{
    /// <summary>
    /// Valida una entidad con su validador de FluentValidation, fuera de la validacion automatica de MVC.
    /// </summary>
    /// <remarks>
    /// Lo usan PATCH (la validacion automatica ve el Delta, no la entidad resultante) y el $ref de una relacion simple.
    /// </remarks>
    public interface IValidadorEntidades
    {
        /// <summary>
        /// Mensajes de error de la entidad (vacio si es valida o si no tiene validador).
        /// </summary>
        Task<IReadOnlyList<string>> ValidarAsync<TBe>(TBe entidad);

        /// <summary>
        /// Mensajes de error de la entidad segun su tipo real (sin el proxy de EF): el validador del tipo concreto, o el del
        /// tipo base mas cercano que tenga uno. Lo usa el $ref, que conoce la entidad por su tipo base (Vehiculo, Persona).
        /// </summary>
        Task<IReadOnlyList<string>> ValidarSegunTipoAsync(object entidad);
    }
}
