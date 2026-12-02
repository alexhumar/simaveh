namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Configuracion de los tokens JWT (seccion "Jwt"). La valida <see cref="ValidadorOpcionesJwt"/> al iniciar.
    /// </summary>
    public class OpcionesJwt
    {
        /// <summary>
        /// Nombre de la seccion de configuracion.
        /// </summary>
        public const string Seccion = "Jwt";

        /// <summary>
        /// Largo minimo de <see cref="Clave"/>.
        /// </summary>
        public const int LargoMinimoClave = 32;

        /// <summary>
        /// Emisor del token (claim iss).
        /// </summary>
        public string Emisor { get; set; } = "SiMaVeh";

        /// <summary>
        /// Audiencia del token (claim aud).
        /// </summary>
        public string Audiencia { get; set; } = "SiMaVeh";

        /// <summary>
        /// Clave simetrica de firma (HMAC-SHA256), de al menos <see cref="LargoMinimoClave"/> caracteres. Es un secreto:
        /// va en user-secrets o en variables de entorno, nunca en un appsettings versionado.
        /// En Development, si falta, <see cref="ConfiguradorOpcionesJwt"/> genera una efimera.
        /// </summary>
        public string Clave { get; set; }

        /// <summary>
        /// Duracion del token, en minutos.
        /// </summary>
        public int MinutosExpiracion { get; set; } = 480;
    }
}
