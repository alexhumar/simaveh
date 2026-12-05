namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Restablecimiento de la contrasena de una cuenta (lo hace un administrador).
    /// </summary>
    public record SolicitudRestablecerPassword(string Password);
}
