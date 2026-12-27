using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess.Model.Identidad;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// Tokens de refresco rotativos (ver <see cref="IServicioRefresco"/>), guardados como hash en
    /// <see cref="SiMaVehIdentidadContext.SesionesRefresco"/>.
    /// </summary>
    public class ServicioRefresco(
        SiMaVehIdentidadContext contexto,
        UserManager<Cuenta> userManager,
        IOptions<OpcionesJwt> opciones,
        TimeProvider reloj) : IServicioRefresco
    {
        /// <summary>
        /// Margen en el que presentar un token recien reemplazado no revoca la sesion: dos pestañas que refrescan a la vez,
        /// o un reintento despues de un corte. El pedido igual se rechaza.
        /// </summary>
        public static readonly TimeSpan GraciaReuso = TimeSpan.FromSeconds(30);

        private const int BytesToken = 32;

        private readonly OpcionesJwt opciones = opciones.Value;

        /// <inheritdoc/>
        public async Task<TokenEmitido> EmitirAsync(Cuenta cuenta)
        {
            var ahora = Ahora();

            //Las sesiones vencidas de la cuenta ya no sirven ni para detectar un reuso.
            contexto.SesionesRefresco.RemoveRange(await contexto.SesionesRefresco.Where(s => s.CuentaId == cuenta.Id && s.ExpiraEn <= ahora).ToListAsync());

            var (sesion, token) = Nueva(cuenta, Guid.NewGuid(), ahora);
            contexto.SesionesRefresco.Add(sesion);
            await contexto.SaveChangesAsync();

            return token;
        }

        /// <inheritdoc/>
        public async Task<ResultadoOperacion<CanjeRefresco>> CanjearAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return ResultadoOperacion<CanjeRefresco>.Invalida(MensajesSeguridad.FaltaTokenRefresco);
            }

            var ahora = Ahora();
            var hash = Hash(token);
            var sesion = await contexto.SesionesRefresco.SingleOrDefaultAsync(s => s.HashToken == hash);
            if (sesion == null || sesion.RevocadaEn != null || sesion.ExpiraEn <= ahora)
            {
                return Vencida();
            }

            if (sesion.ReemplazadaEn is DateTime reemplazada)
            {
                //Ya se canjeo: fuera del margen de gracia, alguien mas tiene (o tenia) el token, y se corta la sesion.
                if (ahora - reemplazada > GraciaReuso)
                {
                    await RevocarFamiliaAsync(sesion.Familia, ahora);
                }

                return Vencida();
            }

            //La cuenta cambio (contrasena, rol, persona vinculada, bloqueo) o se borro: la sesion termina, como el token de acceso.
            var cuenta = await userManager.FindByIdAsync(sesion.CuentaId.ToString());
            if (cuenta == null || cuenta.SecurityStamp != sesion.SelloCuenta || await userManager.IsLockedOutAsync(cuenta))
            {
                await RevocarFamiliaAsync(sesion.Familia, ahora);
                return Vencida();
            }

            var (siguiente, emitido) = Nueva(cuenta, sesion.Familia, ahora);
            sesion.ReemplazadaEn = ahora;
            sesion.ReemplazadaPor = siguiente;
            try
            {
                //ReemplazadaEn es token de concurrencia: de dos canjes simultaneos del mismo token, prospera uno solo.
                await contexto.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                contexto.ChangeTracker.Clear();
                return Vencida();
            }

            return ResultadoOperacion<CanjeRefresco>.Exitosa(new CanjeRefresco(cuenta, emitido));
        }

        /// <inheritdoc/>
        public async Task RevocarAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return;
            }

            var hash = Hash(token);
            var sesion = await contexto.SesionesRefresco.SingleOrDefaultAsync(s => s.HashToken == hash);
            if (sesion != null)
            {
                await RevocarFamiliaAsync(sesion.Familia, Ahora());
            }
        }

        private async Task RevocarFamiliaAsync(Guid familia, DateTime ahora)
        {
            foreach (var sesion in await contexto.SesionesRefresco.Where(s => s.Familia == familia && s.RevocadaEn == null).ToListAsync())
            {
                sesion.RevocadaEn = ahora;
            }

            await contexto.SaveChangesAsync();
        }

        private (SesionRefresco Sesion, TokenEmitido Token) Nueva(Cuenta cuenta, Guid familia, DateTime ahora)
        {
            var token = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(BytesToken));
            var sesion = new SesionRefresco
            {
                CuentaId = cuenta.Id,
                HashToken = Hash(token),
                Familia = familia,
                SelloCuenta = cuenta.SecurityStamp,
                CreadaEn = ahora,
                ExpiraEn = ahora.AddDays(opciones.DiasRefresco)
            };

            return (sesion, new TokenEmitido(token, new DateTimeOffset(sesion.ExpiraEn, TimeSpan.Zero)));
        }

        private static ResultadoOperacion<CanjeRefresco> Vencida() => ResultadoOperacion<CanjeRefresco>.NoAutenticada(MensajesSeguridad.SesionVencida);

        private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        /// <summary>
        /// Hora UTC con la precision de PostgreSQL (microsegundos), asi lo guardado se compara igual que lo calculado.
        /// </summary>
        private DateTime Ahora()
        {
            var ahora = reloj.GetUtcNow().UtcDateTime;
            return ahora.AddTicks(-(ahora.Ticks % 10));
        }
    }
}
