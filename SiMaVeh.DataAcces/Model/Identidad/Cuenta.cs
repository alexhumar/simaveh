using Microsoft.AspNetCore.Identity;

namespace SiMaVeh.DataAccess.Model.Identidad
{
    /// <summary>
    /// Cuenta de acceso a la API (ASP.NET Identity). Es independiente del modelo de dominio:
    /// una cuenta puede estar vinculada a un <see cref="Domain.Models.Usuario"/> mediante <see cref="UsuarioId"/>.
    /// </summary>
    public class Cuenta : IdentityUser<long>
    {
        /// <summary>
        /// Id del Usuario del dominio vinculado a la cuenta (opcional; un administrador puede no tenerlo).
        /// </summary>
        public long? UsuarioId { get; set; }

        /// <summary>
        /// La contrasena fue asignada por otra persona (cuenta inicial, alta o restablecimiento por un administrador)
        /// y conviene que el titular la cambie.
        /// </summary>
        public bool DebeCambiarPassword { get; set; }
    }
}
