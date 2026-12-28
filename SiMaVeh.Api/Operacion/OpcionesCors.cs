using System;

namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Origenes desde los que un navegador puede llamar a la API (seccion "Cors").
    /// </summary>
    /// <remarks>
    /// Sin origenes no hay CORS: el front tiene que servirse desde el mismo origen que la API, o detras de un proxy que
    /// los una (como el de desarrollo de simaveh-ui). Cada origen es esquema, host y puerto, sin barra final ni ruta:
    /// <c>https://simaveh.ejemplo.com</c>.
    /// </remarks>
    public class OpcionesCors
    {
        /// <summary>
        /// Nombre de la seccion de configuracion.
        /// </summary>
        public const string Seccion = "Cors";

        /// <summary>
        /// Origenes permitidos.
        /// </summary>
        public string[] Origenes { get; set; } = [];

        /// <summary>
        /// Verdadero si hay al menos un origen configurado.
        /// </summary>
        public bool Habilitado => Origenes.Length > 0;
    }
}
