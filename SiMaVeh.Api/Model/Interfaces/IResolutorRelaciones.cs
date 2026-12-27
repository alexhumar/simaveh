using SiMaVeh.Api.Model;
using System;
using System.Collections.Generic;

namespace SiMaVeh.Api.Model.Interfaces
{
    /// <summary>
    /// Relaciones simples que se pueden asignar en el cuerpo de un alta o una edicion (<c>Navegacion@odata.bind</c>), y
    /// como se asigna cada una. Son las mismas que admite el PUT de $ref.
    /// </summary>
    public interface IResolutorRelaciones
    {
        /// <summary>
        /// Como se asigna la navegacion del tipo, o null si no es una relacion simple asignable.
        /// </summary>
        CambioRelacion Resolver(Type tipo, string navegacion);

        /// <summary>
        /// Nombres de las relaciones simples asignables del tipo (incluidas las heredadas), en orden alfabetico.
        /// </summary>
        IReadOnlyList<string> Asignables(Type tipo);
    }
}
