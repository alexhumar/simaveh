namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Cambio de la contrasena propia.
    /// </summary>
    public record SolicitudCambioPassword(string PasswordActual, string PasswordNueva);
}
