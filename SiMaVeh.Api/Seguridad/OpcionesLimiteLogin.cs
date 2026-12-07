namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Limite de intentos de inicio de sesion por direccion IP (seccion "LimiteLogin"), con una ventana fija.
    /// </summary>
    /// <remarks>
    /// Complementa el bloqueo de cuentas de Identity: sin el, cualquiera podria bloquear una cuenta (por ejemplo, la del
    /// administrador) repitiendo intentos fallidos, o probar contrasenas contra muchas cuentas.
    /// </remarks>
    public class OpcionesLimiteLogin
    {
        /// <summary>
        /// Nombre de la seccion de configuracion.
        /// </summary>
        public const string Seccion = "LimiteLogin";

        /// <summary>
        /// Intentos permitidos por IP en cada ventana.
        /// </summary>
        public int Intentos { get; set; } = 10;

        /// <summary>
        /// Duracion de la ventana, en segundos.
        /// </summary>
        public int VentanaSegundos { get; set; } = 60;
    }
}
