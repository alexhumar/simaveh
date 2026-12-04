using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Matriz de acceso: que roles pueden ejecutar cada operacion de escritura sobre cada entity set.
    /// </summary>
    public interface IPoliticaAccesoEntidades
    {
        /// <summary>
        /// Roles que pueden ejecutar la operacion.
        /// </summary>
        /// <param name="operacion">Operacion de escritura.</param>
        /// <param name="entitySet">Entity set de la ruta (en un alta desde el padre, el del padre).</param>
        /// <param name="navegacion">Solo para <see cref="Seguridad.OperacionEntidad.AltaDesdePadre"/>: la navegacion de coleccion del padre.</param>
        IReadOnlyList<string> Roles(Seguridad.OperacionEntidad operacion, string entitySet, string navegacion = null);
    }
}
