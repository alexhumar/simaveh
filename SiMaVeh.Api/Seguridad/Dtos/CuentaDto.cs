using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad.Dtos
{
    /// <summary>
    /// Datos publicos de una cuenta.
    /// </summary>
    public record CuentaDto(
        long Id,
        string Usuario,
        string Email,
        IReadOnlyList<string> Roles,
        long? UsuarioId,
        bool Bloqueada,
        bool DebeCambiarPassword);
}
