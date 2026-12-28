namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Token de refresco de la sesion, para renovarla o cerrarla.
    /// </summary>
    public record SolicitudRefresco(string TokenRefresco);
}
