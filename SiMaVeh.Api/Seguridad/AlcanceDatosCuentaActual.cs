using Microsoft.AspNetCore.Http;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model.Interfaces;
using System.Linq;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Alcance de los filtros de propiedad segun la cuenta del pedido:
    /// - Sin pedido HTTP (inicializacion, migraciones): sin restriccion.
    /// - Administrador: sin restriccion.
    /// - Cualquier otra cuenta: solo los datos del Usuario vinculado (sin vinculo, ninguno).
    /// </summary>
    public class AlcanceDatosCuentaActual(IHttpContextAccessor httpContextAccessor, ICuentaActual cuentaActual) : IAlcanceDatos
    {
        /// <inheritdoc/>
        public bool SinRestriccion =>
            httpContextAccessor.HttpContext == null || cuentaActual.Roles.Contains(Roles.Administrador);

        /// <inheritdoc/>
        public long? UsuarioId => cuentaActual.UsuarioId;
    }
}
