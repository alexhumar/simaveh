using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Model.Interfaces
{
    /// <summary>
    /// Asigna las relaciones simples que llegaron en el cuerpo del pedido (<c>Navegacion@odata.bind</c>), antes de guardar,
    /// con las mismas reglas que el PUT de $ref: enlace valido, entidad existente y visible para la cuenta, y el metodo de
    /// relacion del dominio.
    /// </summary>
    public interface IAplicadorEnlaces
    {
        /// <summary>
        /// Si el cuerpo del pedido trajo enlaces.
        /// </summary>
        bool HayEnlaces { get; }

        /// <summary>
        /// Asigna a la entidad las relaciones de los enlaces del cuerpo. No guarda: el llamador valida la entidad
        /// resultante y guarda todo junto.
        /// </summary>
        /// <returns>Un mensaje por cada enlace que no se pudo asignar (vacio si se asignaron todos). Si hay errores, la entidad
        /// puede haber quedado con algunas relaciones asignadas: no hay que guardarla.</returns>
        Task<IReadOnlyList<string>> AplicarAsync<TBe>(TBe entidad) where TBe : class;
    }
}
