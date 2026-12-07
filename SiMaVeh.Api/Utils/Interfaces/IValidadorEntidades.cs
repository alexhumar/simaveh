using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Utils.Interfaces
{
    /// <summary>
    /// Valida una entidad con su validador de FluentValidation, fuera de la validacion automatica de MVC.
    /// </summary>
    /// <remarks>
    /// Lo usa PATCH: la validacion automatica ve el Delta, no la entidad resultante.
    /// </remarks>
    public interface IValidadorEntidades
    {
        /// <summary>
        /// Mensajes de error de la entidad (vacio si es valida o si no tiene validador).
        /// </summary>
        Task<IReadOnlyList<string>> ValidarAsync<TBe>(TBe entidad);
    }
}
