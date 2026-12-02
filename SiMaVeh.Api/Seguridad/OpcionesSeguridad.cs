namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Configuracion de los tokens JWT (seccion "Jwt").
    /// </summary>
    public class OpcionesJwt
    {
        /// <summary>
        /// Nombre de la seccion de configuracion.
        /// </summary>
        public const string Seccion = "Jwt";

        /// <summary>
        /// Emisor del token (claim iss).
        /// </summary>
        public string Emisor { get; set; } = "SiMaVeh";

        /// <summary>
        /// Audiencia del token (claim aud).
        /// </summary>
        public string Audiencia { get; set; } = "SiMaVeh";

        /// <summary>
        /// Clave simetrica de firma (HMAC-SHA256), de al menos 32 caracteres. Es un secreto: va en user-secrets o
        /// en variables de entorno, nunca en un appsettings versionado.
        /// </summary>
        public string Clave { get; set; }

        /// <summary>
        /// Duracion del token, en minutos.
        /// </summary>
        public int MinutosExpiracion { get; set; } = 480;
    }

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
