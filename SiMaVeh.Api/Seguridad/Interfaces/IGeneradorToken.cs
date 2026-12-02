using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Token emitido y su vencimiento.
    /// </summary>
    public record TokenEmitido(string Token, DateTimeOffset ExpiraEn);

    /// <summary>
    /// Emite los tokens JWT de acceso.
    /// </summary>
    public interface IGeneradorToken
    {
        /// <summary>
        /// Genera un token para la cuenta con sus roles.
        /// </summary>
        TokenEmitido Generar(Cuenta cuenta, IEnumerable<string> roles);
    }
}
