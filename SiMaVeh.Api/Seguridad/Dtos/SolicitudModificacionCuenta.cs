namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Modificacion de una cuenta (la hace un administrador).
    /// </summary>
    public record SolicitudModificacionCuenta(string Email, string Rol, bool Bloqueada, long? UsuarioId);
}
