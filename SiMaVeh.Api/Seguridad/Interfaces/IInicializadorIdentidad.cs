using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Crea los roles y, si no hay ningun administrador, la cuenta de administrador inicial.
    /// </summary>
    public interface IInicializadorIdentidad
    {
        /// <summary>
        /// Ejecuta la inicializacion. Es idempotente.
        /// </summary>
        Task InicializarAsync();
    }
}
