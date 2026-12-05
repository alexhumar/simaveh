using System;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Token emitido y su vencimiento.
    /// </summary>
    public record TokenEmitido(string Token, DateTimeOffset ExpiraEn);
}
