using SiMaVeh.DataAccess.Model.Identidad;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Resultado de canjear un token de refresco: la cuenta y el token de refresco siguiente de la sesion.
    /// </summary>
    public record CanjeRefresco(Cuenta Cuenta, TokenEmitido TokenRefresco);
}
