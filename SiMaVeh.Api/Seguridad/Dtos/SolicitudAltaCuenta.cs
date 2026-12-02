namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Alta de una cuenta (la hace un administrador).
    /// </summary>
    public record SolicitudAltaCuenta(string Usuario, string Email, string Password, string Rol, long? UsuarioId);
}
