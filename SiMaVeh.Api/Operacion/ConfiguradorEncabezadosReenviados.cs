using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;
using System.Net;
using IPNetwork = System.Net.IPNetwork;

namespace SiMaVeh.Api.Operacion
{
    /// <summary>
    /// Encabezados reenviados (X-Forwarded-For y X-Forwarded-Proto) a partir de <see cref="OpcionesProxy"/>: reemplaza los
    /// proxies y redes por defecto (solo localhost) por los configurados.
    /// </summary>
    /// <remarks>
    /// Sin limite de saltos: el middleware recorre X-Forwarded-For de derecha a izquierda mientras la direccion anterior
    /// sea un proxy de confianza, asi que una cadena de proxies conocidos llega a la IP del cliente y una direccion
    /// agregada por el cliente no se toma.
    /// </remarks>
    public class ConfiguradorEncabezadosReenviados(IOptions<OpcionesProxy> proxy) : IConfigureOptions<ForwardedHeadersOptions>
    {
        /// <inheritdoc/>
        public void Configure(ForwardedHeadersOptions options)
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = null;
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Clear();
            foreach (var ip in proxy.Value.Conocidos)
            {
                options.KnownProxies.Add(IPAddress.Parse(ip));
            }

            foreach (var red in proxy.Value.Redes)
            {
                options.KnownIPNetworks.Add(IPNetwork.Parse(red));
            }
        }
    }
}
