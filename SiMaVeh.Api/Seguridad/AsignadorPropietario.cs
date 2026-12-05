using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Model.Interfaces;
using SiMaVeh.DataAccess.Repository;
using SiMaVeh.Domain.Models;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Asigna el dueno de un vehiculo que da de alta un Usuario (ver <see cref="IAsignadorPropietario"/>).
    /// </summary>
    public class AsignadorPropietario(IAlcanceDatos alcance, IRepository<Usuario, long> usuarios) : IAsignadorPropietario
    {
        /// <inheritdoc/>
        public async Task<ResultadoOperacion> AsignarAsync(Vehiculo vehiculo)
        {
            if (alcance.SinRestriccion)
            {
                return ResultadoOperacion.Exitosa();
            }

            var usuario = alcance.UsuarioId is long id ? await usuarios.FindAsync(id) : null;
            if (usuario == null)
            {
                return ResultadoOperacion.Invalida(MensajesSeguridad.CuentaSinUsuarioVinculado);
            }

            //Metodo de relacion del dominio: mantiene consistentes ambos lados (Usuario.Vehiculos).
            vehiculo.Cambiar(usuario);
            return ResultadoOperacion.Exitosa();
        }
    }
}
