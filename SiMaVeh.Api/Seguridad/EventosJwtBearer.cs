using Microsoft.AspNetCore.Authentication.JwtBearer;
using SiMaVeh.Api.Seguridad.Interfaces;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Eventos de la autenticacion JWT (se resuelven por pedido, via JwtBearerOptions.EventsType): despues de validar
    /// firma y vencimiento, verifica con <see cref="IValidadorSesion"/> que la sesion siga vigente.
    /// </summary>
    public class EventosJwtBearer(IValidadorSesion validadorSesion) : JwtBearerEvents
    {
        /// <inheritdoc/>
        public override async Task TokenValidated(TokenValidatedContext context)
        {
            if (!await validadorSesion.EsValidaAsync(context.Principal))
            {
                context.Fail("La sesion ya no es valida: la cuenta cambio o fue eliminada.");
            }
        }
    }
}
