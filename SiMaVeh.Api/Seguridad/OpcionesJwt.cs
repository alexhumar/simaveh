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
        /// Duracion del token de acceso, en minutos. Al vencer, el cliente lo renueva con el token de refresco.
        /// </summary>
        public int MinutosExpiracion { get; set; } = 30;

        /// <summary>
        /// Duracion del token de refresco, en dias: la sesion se cierra si pasa ese tiempo sin usarse (cada refresco emite
        /// uno nuevo con el plazo completo).
        /// </summary>
        public int DiasRefresco { get; set; } = 7;
    }
}
