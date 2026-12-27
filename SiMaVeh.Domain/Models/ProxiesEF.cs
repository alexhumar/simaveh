using System;

namespace SiMaVeh.Domain.Models
{
    /// <summary>
    /// Proxies de lazy loading de EF (Castle): una entidad cargada por EF es una instancia de un tipo derivado generado.
    /// </summary>
    public static class ProxiesEF
    {
        /// <summary>
        /// Namespace de los tipos que genera Castle para los proxies.
        /// </summary>
        public const string Namespace = "Castle.Proxies";

        /// <summary>
        /// Tipo de la entidad sin el proxy: el de la clase del dominio.
        /// </summary>
        public static Type TipoReal(object entidad)
        {
            ArgumentNullException.ThrowIfNull(entidad);

            var tipo = entidad.GetType();

            return tipo.Namespace == Namespace ? tipo.BaseType : tipo;
        }
    }
}
