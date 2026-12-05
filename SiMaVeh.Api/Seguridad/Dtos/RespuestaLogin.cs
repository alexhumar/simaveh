using System;

namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Resultado de un inicio de sesion (o de un cambio de contrasena, que emite un token nuevo).
    /// </summary>
    public record RespuestaLogin(string Token, DateTimeOffset ExpiraEn, CuentaDto Cuenta);
}
