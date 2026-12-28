using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Model.Interfaces
{
    /// <summary>
    /// Verifica, antes de borrar, si otras entidades referencian a la que se quiere borrar.
    /// </summary>
    public interface IVerificadorBorrado
    {
        /// <summary>
        /// Tipos de las entidades que referencian a <paramref name="entidad"/> (sin repetir), o una lista vacia si se
        /// puede borrar. Los vinculos N:M no cuentan: se quitan solos al borrar.
        /// </summary>
        /// <param name="entidad">Entidad cargada por el contexto del dominio.</param>
        Task<IReadOnlyList<Type>> RelacionesQueImpidenBorrarAsync(object entidad);
    }
}
