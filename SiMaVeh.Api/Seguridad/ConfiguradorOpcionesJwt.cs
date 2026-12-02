using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Security.Cryptography;

namespace SiMaVeh.Api.Seguridad
{
    /// <summary>
    /// En Development, si no se configuro <see cref="OpcionesJwt.Clave"/>, genera una clave efimera (los tokens dejan de
    /// valer al reiniciar). En otros entornos no completa nada: <see cref="ValidadorOpcionesJwt"/> rechaza la falta de clave.
    /// </summary>
    public class ConfiguradorOpcionesJwt(IHostEnvironment entorno) : IPostConfigureOptions<OpcionesJwt>
    {
        private readonly Lazy<string> claveEfimera = new(() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));

        /// <inheritdoc/>
        public void PostConfigure(string name, OpcionesJwt opciones)
        {
            if (string.IsNullOrWhiteSpace(opciones.Clave) && entorno.IsDevelopment())
            {
                opciones.Clave = claveEfimera.Value;
            }
        }
    }
}
