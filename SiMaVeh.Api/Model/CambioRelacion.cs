using System;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Como se asigna una relacion simple de una entidad: el tipo relacionado, el tipo de su clave y el metodo de relacion
    /// del dominio que la cambia (mantiene los dos lados de la relacion).
    /// </summary>
    /// <param name="Navegacion">Nombre de la navegacion.</param>
    /// <param name="TipoRelacionado">Tipo de la navegacion (puede ser abstracto: Persona, Vehiculo, Recambio).</param>
    /// <param name="TipoClave">Tipo de la clave del tipo relacionado.</param>
    /// <param name="Cambiar">Aplica el cambio: (entidad, relacionada).</param>
    public sealed record CambioRelacion(string Navegacion, Type TipoRelacionado, Type TipoClave, Action<object, object> Cambiar);
}
