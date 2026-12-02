using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Matriz de acceso por entity set.
    /// </summary>
    public interface IPoliticaAccesoEntidades
    {
        /// <summary>
        /// Roles que pueden crear, modificar, borrar y cambiar relaciones ($ref) en el entity set.
        /// </summary>
        /// <param name="entitySet">Nombre del entity set de OData (ej. "Paises").</param>
        IReadOnlyList<string> RolesConEscritura(string entitySet);
    }
}
