using System;

namespace SiMaVeh.Api.Utils.Interfaces
{
    /// <summary>
    /// Interpreta los enlaces de los $ref (<c>@odata.id</c>) con el modelo EDM.
    /// </summary>
    public interface IUriParser
    {
        /// <summary>
        /// Obtiene la clave de la entidad a la que apunta un enlace absoluto de la forma .../simaveh/Set(clave).
        /// </summary>
        /// <typeparam name="TRelatedBe">Tipo de la navegacion: el entity set del enlace tiene que ser de ese tipo o de un derivado.</typeparam>
        /// <typeparam name="TKey">Tipo de la clave.</typeparam>
        /// <param name="enlace">Enlace del $ref.</param>
        /// <param name="clave">Clave de la entidad, si el enlace es valido.</param>
        /// <returns>Si el enlace es valido para la navegacion. Un enlace mal formado, sin clave o de otro tipo no lo es.</returns>
        bool TryParsearEnlace<TRelatedBe, TKey>(Uri enlace, out TKey clave);
    }
}
