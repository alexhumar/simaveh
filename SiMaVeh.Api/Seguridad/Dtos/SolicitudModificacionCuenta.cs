namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Modificacion de una cuenta (la hace un administrador). Con rol Usuario tiene que quedar vinculada: a un Usuario
    /// existente (<see cref="UsuarioId"/>) o a uno nuevo que se crea en el mismo paso (<see cref="NuevoUsuario"/>).
    /// </summary>
    public record SolicitudModificacionCuenta(string Email, string Rol, bool Bloqueada, long? UsuarioId,
        SolicitudNuevoUsuario NuevoUsuario = null);
}
