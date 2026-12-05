namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Datos de un Usuario del dominio que se crea junto con su cuenta (o al vincularla).
    /// </summary>
    public record SolicitudNuevoUsuario(string Nombre, string Apellido, string NumeroDocumento);
}
