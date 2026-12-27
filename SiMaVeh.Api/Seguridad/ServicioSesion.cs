using Microsoft.AspNetCore.Identity;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Dtos;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Model.Identidad;
using System.Linq;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Sesion de la cuenta (ver <see cref="IServicioSesion"/>).
    /// </summary>
    public class ServicioSesion(
        UserManager<Cuenta> userManager,
        SignInManager<Cuenta> signInManager,
        IGeneradorToken generadorToken,
        IServicioCuentas servicioCuentas,
        ICuentaActual cuentaActual,
        IValidadorSesion validadorSesion,
        IServicioRefresco servicioRefresco) : IServicioSesion
    {
        /// <inheritdoc/>
        public async Task<ResultadoOperacion<RespuestaLogin>> IniciarAsync(SolicitudLogin solicitud)
        {
            if (string.IsNullOrWhiteSpace(solicitud?.Usuario) || string.IsNullOrEmpty(solicitud.Password))
            {
                return ResultadoOperacion<RespuestaLogin>.Invalida(MensajesSeguridad.FaltanCredenciales);
            }

            var cuenta = await userManager.FindByNameAsync(solicitud.Usuario.Trim());
            if (cuenta == null
                || !(await signInManager.CheckPasswordSignInAsync(cuenta, solicitud.Password, lockoutOnFailure: true)).Succeeded)
            {
                return ResultadoOperacion<RespuestaLogin>.NoAutenticada(MensajesSeguridad.CredencialesInvalidas);
            }

            return ResultadoOperacion<RespuestaLogin>.Exitosa(await RespuestaAsync(cuenta));
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<CuentaDto>> CuentaActualAsync()
        {
            var cuenta = await BuscarCuentaActualAsync();

            return cuenta == null
                ? ResultadoOperacion<CuentaDto>.NoAutenticada()
                : ResultadoOperacion<CuentaDto>.Exitosa(await servicioCuentas.ADtoAsync(cuenta));
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<RespuestaLogin>> CambiarPasswordAsync(SolicitudCambioPassword solicitud)
        {
            if (string.IsNullOrEmpty(solicitud?.PasswordActual) || string.IsNullOrEmpty(solicitud.PasswordNueva))
            {
                return ResultadoOperacion<RespuestaLogin>.Invalida(MensajesSeguridad.FaltanPasswords);
            }

            var cuenta = await BuscarCuentaActualAsync();
            if (cuenta == null)
            {
                return ResultadoOperacion<RespuestaLogin>.NoAutenticada();
            }

            //ChangePasswordAsync renueva el security stamp: el token actual deja de valer y se emite uno nuevo.
            var resultado = await userManager.ChangePasswordAsync(cuenta, solicitud.PasswordActual, solicitud.PasswordNueva);
            if (!resultado.Succeeded)
            {
                return ResultadoOperacion<RespuestaLogin>.Invalida(resultado.Errors.Select(e => e.Description).ToList());
            }

            cuenta.DebeCambiarPassword = false;
            await userManager.UpdateAsync(cuenta);
            validadorSesion.Invalidar(cuenta.Id);

            return ResultadoOperacion<RespuestaLogin>.Exitosa(await RespuestaAsync(cuenta));
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<RespuestaLogin>> RefrescarAsync(SolicitudRefresco solicitud)
        {
            var canje = await servicioRefresco.CanjearAsync(solicitud?.TokenRefresco);
            if (!canje.EsExitosa)
            {
                return canje.Estado == EstadoOperacion.Invalida
                    ? ResultadoOperacion<RespuestaLogin>.Invalida(canje.Errores)
                    : ResultadoOperacion<RespuestaLogin>.NoAutenticada(MensajesSeguridad.SesionVencida);
            }

            return ResultadoOperacion<RespuestaLogin>.Exitosa(await RespuestaAsync(canje.Valor.Cuenta, canje.Valor.TokenRefresco));
        }

        /// <inheritdoc/>
        public Task CerrarSesionAsync(SolicitudRefresco solicitud) => servicioRefresco.RevocarAsync(solicitud?.TokenRefresco);

        /// <summary>
        /// Tokens de acceso y de refresco: el de refresco, de una sesion nueva si no viene de un canje.
        /// </summary>
        private async Task<RespuestaLogin> RespuestaAsync(Cuenta cuenta, TokenEmitido refresco = null)
        {
            var token = generadorToken.Generar(cuenta, await userManager.GetRolesAsync(cuenta));
            refresco ??= await servicioRefresco.EmitirAsync(cuenta);

            return new RespuestaLogin(token.Token, token.ExpiraEn, refresco.Token, refresco.ExpiraEn, await servicioCuentas.ADtoAsync(cuenta));
        }

        private async Task<Cuenta> BuscarCuentaActualAsync() =>
            cuentaActual.Id is long id ? await userManager.FindByIdAsync(id.ToString()) : null;
    }
}
