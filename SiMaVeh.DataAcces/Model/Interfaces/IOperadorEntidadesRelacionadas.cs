using SiMaVeh.Domain.Models;
using System;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Model.Interfaces
{
    /// <summary>
    /// Aplica una operacion sobre la relacion entre una entidad destino y una entidad relacionada,
    /// y persiste el resultado.
    /// </summary>
    public interface IOperadorEntidadesRelacionadas
    {
        /// <summary>
        /// Busca la entidad destino y la relacionada; si ambas existen, aplica la accion y guarda los cambios.
        /// </summary>
        /// <param name="targetBeKey">Clave de la entidad destino.</param>
        /// <param name="relatedBeKey">Clave de la entidad relacionada.</param>
        /// <param name="accion">Cambio sobre la entidad destino.</param>
        /// <param name="antesDeGuardar">Control opcional de la entidad destino ya cambiada, antes de guardar (por ejemplo,
        /// validarla). Si lanza una excepcion, no se guarda nada.</param>
        /// <returns>false si alguna de las dos entidades no existe</returns>
        Task<bool> AplicarAsync<TTargetBe, TTargetBeId, TRelatedBe, TRelatedBeId>(TTargetBeId targetBeKey, TRelatedBeId relatedBeKey, Action<TTargetBe, TRelatedBe> accion,
            Func<TTargetBe, Task> antesDeGuardar = null)
            where TTargetBe : DomainMember<TTargetBeId>
            where TRelatedBe : DomainMember<TRelatedBeId>;

        /// <summary>
        /// Busca la entidad destino; si existe, aplica la accion y guarda los cambios.
        /// </summary>
        /// <param name="targetBeKey">Clave de la entidad destino.</param>
        /// <param name="accion">Cambio sobre la entidad destino.</param>
        /// <param name="antesDeGuardar">Control opcional de la entidad destino ya cambiada, antes de guardar.</param>
        /// <returns>false si la entidad destino no existe</returns>
        Task<bool> AplicarAsync<TTargetBe, TTargetBeId>(TTargetBeId targetBeKey, Action<TTargetBe> accion, Func<TTargetBe, Task> antesDeGuardar = null)
            where TTargetBe : DomainMember<TTargetBeId>;
    }
}
