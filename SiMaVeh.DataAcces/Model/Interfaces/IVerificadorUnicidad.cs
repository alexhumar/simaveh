using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.DataAccess.Model.Interfaces
{
    /// <summary>
    /// Antes de guardar, busca entre las altas y ediciones pendientes datos que ya existen y no se pueden repetir
    /// (ver <see cref="VerificadorUnicidad.Reglas"/>).
    /// </summary>
    public interface IVerificadorUnicidad
    {
        /// <summary>
        /// Devuelve un mensaje por cada dato repetido entre los cambios pendientes del contexto, o una lista vacia.
        /// </summary>
        /// <param name="contexto">Contexto que se va a guardar.</param>
        /// <param name="cancellationToken"></param>
        Task<IReadOnlyList<string>> VerificarAsync(DbContext contexto, CancellationToken cancellationToken = default);
    }
}