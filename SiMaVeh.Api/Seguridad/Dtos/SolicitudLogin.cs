namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Credenciales para iniciar sesion.
    /// </summary>
    public record SolicitudLogin(string Usuario, string Password);
}
