namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Proxies inversos de confianza (seccion "Proxy"), cuyos encabezados X-Forwarded-For y X-Forwarded-Proto se aceptan.
    /// </summary>
    /// <remarks>
    /// Detras de un proxy, la IP del pedido es la del proxy: sin esto, el limite de intentos de login seria comun a todos
    /// los clientes. Solo se aceptan los encabezados de un pedido que llega desde un proxy conocido o desde una de las
    /// redes; si no hay ninguno configurado, los encabezados se ignoran (un cliente podria falsificarlos).
    /// </remarks>
    public class OpcionesProxy
    {
        /// <summary>
        /// Nombre de la seccion de configuracion.
        /// </summary>
        public const string Seccion = "Proxy";

        /// <summary>
        /// Direcciones IP de los proxies (ej. 10.0.0.5).
        /// </summary>
        public string[] Conocidos { get; set; } = [];

        /// <summary>
        /// Redes de los proxies, en notacion CIDR (ej. 10.0.0.0/8).
        /// </summary>
        public string[] Redes { get; set; } = [];

        /// <summary>
        /// Verdadero si hay al menos un proxy o una red configurados.
        /// </summary>
        public bool Habilitado => Conocidos.Length > 0 || Redes.Length > 0;
    }
}
