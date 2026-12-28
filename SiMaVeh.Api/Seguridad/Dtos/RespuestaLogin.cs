using System;

namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Resultado de un inicio de sesion (o de un refresco o un cambio de contrasena, que emiten tokens nuevos): el token de
    /// acceso, el de refresco (rotativo: cada uno se canjea una sola vez) y la cuenta.
    /// </summary>
    public record RespuestaLogin(string Token, DateTimeOffset ExpiraEn, string TokenRefresco, DateTimeOffset TokenRefrescoExpiraEn, CuentaDto Cuenta);
}
