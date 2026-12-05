using SiMaVeh.Api.Utils;
using SiMaVeh.Domain.Models;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad.Interfaces
{
    /// <summary>
    /// Asigna el dueno de un vehiculo que da de alta un Usuario.
    /// </summary>
    public interface IAsignadorPropietario
    {
        /// <summary>
        /// Si la cuenta tiene alcance restringido (rol Usuario), el vehiculo queda a nombre de su Usuario vinculado.
        /// Invalida si la cuenta no esta vinculada. Sin restriccion (administrador) no cambia nada.
        /// </summary>
        Task<ResultadoOperacion> AsignarAsync(Vehiculo vehiculo);
    }
}
