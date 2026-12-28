using System;

namespace SiMaVeh.Api.Model
{
    /// <summary>
    /// Enlace de una relacion simple que llego en el cuerpo de un alta o una edicion (<c>Navegacion@odata.bind</c>).
    /// </summary>
    /// <param name="Navegacion">Nombre de la navegacion.</param>
    /// <param name="Enlace">URL de la entidad relacionada, tal como llego.</param>
    public sealed record EnlaceCuerpo(string Navegacion, Uri Enlace);
}
