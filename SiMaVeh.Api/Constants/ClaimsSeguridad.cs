namespace SiMaVeh.Api.Constants
{
    /// <summary>
    /// Claims propios de los tokens de acceso (los estandar, como sub o name, vienen de JwtRegisteredClaimNames).
    /// </summary>
    public static class ClaimsSeguridad
    {
        /// <summary>
        /// Roles de la cuenta.
        /// </summary>
        public const string Rol = "role";

        /// <summary>
        /// Id del Usuario del dominio vinculado a la cuenta.
        /// </summary>
        public const string UsuarioId = "usuario_id";

        /// <summary>
        /// Security stamp de la cuenta al emitir el token. Si cambia (rol, bloqueo, contrasena), el token deja de valer.
        /// </summary>
        public const string SelloSeguridad = "sello";
    }
}
