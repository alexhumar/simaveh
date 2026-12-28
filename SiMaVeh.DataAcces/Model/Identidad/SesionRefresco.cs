using System;

namespace SiMaVeh.DataAccess.Model.Identidad
{
    /// <summary>
    /// Token de refresco emitido a una cuenta. Se guarda solo su hash: el token lo tiene el cliente.
    /// </summary>
    /// <remarks>
    /// Los tokens de una misma sesion forman una cadena (<see cref="Familia"/>): cada refresco reemplaza el token por uno
    /// nuevo de la misma familia. Si se presenta uno ya reemplazado (fuera del margen de gracia), se revoca toda la familia:
    /// alguien mas lo tenia.
    /// </remarks>
    public class SesionRefresco
    {
        /// <summary>
        /// Largo del hash guardado (SHA-256 en hexadecimal).
        /// </summary>
        public const int LargoHash = 64;

        public long Id { get; set; }

        /// <summary>
        /// Cuenta duena de la sesion.
        /// </summary>
        public long CuentaId { get; set; }

        /// <summary>
        /// Hash SHA-256 del token (hexadecimal en mayusculas).
        /// </summary>
        public string HashToken { get; set; }

        /// <summary>
        /// Cadena de tokens de una misma sesion (un inicio de sesion).
        /// </summary>
        public Guid Familia { get; set; }

        /// <summary>
        /// Security stamp de la cuenta al emitirlo: si cambio (contrasena, rol, bloqueo), el token ya no vale.
        /// </summary>
        public string SelloCuenta { get; set; }

        public DateTime CreadaEn { get; set; }

        public DateTime ExpiraEn { get; set; }

        /// <summary>
        /// Cuando se canjeo por el token siguiente de la familia. Es el control de concurrencia: dos canjes simultaneos
        /// del mismo token no pueden prosperar los dos.
        /// </summary>
        public DateTime? ReemplazadaEn { get; set; }

        /// <summary>
        /// Id del token que lo reemplazo.
        /// </summary>
        public long? ReemplazadaPorId { get; set; }

        /// <summary>
        /// Token que lo reemplazo (se guarda junto con el canje).
        /// </summary>
        public SesionRefresco ReemplazadaPor { get; set; }

        /// <summary>
        /// Cuando se revoco (cierre de sesion o reuso de un token ya reemplazado).
        /// </summary>
        public DateTime? RevocadaEn { get; set; }
    }
}
