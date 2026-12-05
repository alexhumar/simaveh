using System;

namespace SiMaVeh.Api.Utils.Interfaces
{
    /// <summary>
    /// Interfaz de UriParser
    /// </summary>
    public interface IUriParser
    {
        /// <summary>
        /// GetKeyFromRelatedEntityUri
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <param name="uri"></param>
        /// <returns></returns>
        TKey GetKeyFromRelatedEntityUri<TKey>(Uri uri);

        /// <summary>
        /// Entity set al que apunta la URI de una entidad (ej. "Usuarios" para .../simaveh/Usuarios(3)), o null.
        /// </summary>
        string GetEntitySetFromRelatedEntityUri(Uri uri);
    }
}
