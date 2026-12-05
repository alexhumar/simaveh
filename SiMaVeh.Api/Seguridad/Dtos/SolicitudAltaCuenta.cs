namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Alta de una cuenta (la hace un administrador). Con rol Usuario hay que vincularla: a un Usuario existente
    /// (<see cref="UsuarioId"/>) o a uno nuevo que se crea en el mismo paso (<see cref="NuevoUsuario"/>).
    /// </summary>
    public record SolicitudAltaCuenta(string Usuario, string Email, string Password, string Rol, long? UsuarioId,
        SolicitudNuevoUsuario NuevoUsuario = null);
}
