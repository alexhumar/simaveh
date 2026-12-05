namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Cuenta de administrador que se crea al iniciar si no existe ningun administrador (seccion "AdministradorInicial").
    /// </summary>
    public class OpcionesAdministradorInicial
    {
        /// <summary>
        /// Nombre de la seccion de configuracion.
        /// </summary>
        public const string Seccion = "AdministradorInicial";

        /// <summary>
        /// Nombre de usuario.
        /// </summary>
        public string Usuario { get; set; } = "admin";

        /// <summary>
        /// Contrasena inicial. El valor por defecto es inseguro a proposito (practicidad en desarrollo):
        /// la cuenta queda marcada para cambiarla.
        /// </summary>
        public string Password { get; set; } = "admin";
    }
}
