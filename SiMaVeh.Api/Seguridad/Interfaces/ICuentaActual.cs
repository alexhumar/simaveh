using System.Collections.Generic;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Cuenta autenticada del pedido actual, segun los claims del token.
    /// </summary>
    public interface ICuentaActual
    {
        /// <summary>
        /// Id de la cuenta, o null si el pedido es anonimo.
        /// </summary>
        long? Id { get; }

        /// <summary>
        /// Id del Usuario del dominio vinculado, si lo hay.
        /// </summary>
        long? UsuarioId { get; }

        /// <summary>
        /// Roles de la cuenta.
        /// </summary>
        IReadOnlyList<string> Roles { get; }
    }
}
