using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NLog;
using NLog.Extensions.Logging;
using NLog.Targets;
using NLog.Web;
using SiMaVeh.Api.Operacion;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Test.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Configuracion de operacion: CORS (<see cref="OpcionesCors"/>), encabezados reenviados de proxies de confianza
    /// (<see cref="OpcionesProxy"/>) y carpeta de los logs (nlog.config).
    /// </summary>
    public class OperacionTests
    {
        private const string OrigenFront = "https://simaveh.ejemplo.com";

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static string Clave(string seccion, string opcion, int indice) => $"{seccion}:{opcion}:{indice}";

        #region CORS

        private static Task<IHost> HostConCorsAsync() =>
            HostDePrueba.CrearAsync(new Dictionary<string, string>
            {
                [Clave(OpcionesCors.Seccion, nameof(OpcionesCors.Origenes), 0)] = OrigenFront
            });

        private static async Task<HttpResponseMessage> GetConOrigenAsync(IHost host, string origen)
        {
            var pedido = new HttpRequestMessage(HttpMethod.Get, "/version");
            pedido.Headers.Add("Origin", origen);
            return await host.GetTestClient().SendAsync(pedido, Ct);
        }

        [Fact]
        public async Task SinOrigenesConfigurados_NoHayCors()
        {
            using var host = await HostDePrueba.CrearAsync();

            var respuesta = await GetConOrigenAsync(host, OrigenFront);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.False(respuesta.Headers.Contains("Access-Control-Allow-Origin"));
        }

        [Fact]
        public async Task ConOrigenConfigurado_LoPermite_YNoAOtros()
        {
            using var host = await HostConCorsAsync();

            var permitido = await GetConOrigenAsync(host, OrigenFront);
            var otro = await GetConOrigenAsync(host, "https://otro.ejemplo.com");

            Assert.Equal([OrigenFront], permitido.Headers.GetValues("Access-Control-Allow-Origin"));
            Assert.Contains("Retry-After", permitido.Headers.GetValues("Access-Control-Expose-Headers"));
            Assert.False(otro.Headers.Contains("Access-Control-Allow-Origin"));
        }

        [Fact]
        public async Task ConsultaPrevia_SeRespondeSinSesion()
        {
            using var host = await HostConCorsAsync();
            var pedido = new HttpRequestMessage(HttpMethod.Options, "/simaveh/Marcas(1)");
            pedido.Headers.Add("Origin", OrigenFront);
            pedido.Headers.Add("Access-Control-Request-Method", "PATCH");
            pedido.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");

            var respuesta = await host.GetTestClient().SendAsync(pedido, Ct);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
            Assert.Equal([OrigenFront], respuesta.Headers.GetValues("Access-Control-Allow-Origin"));
            Assert.Contains("PATCH", respuesta.Headers.GetValues("Access-Control-Allow-Methods"));
            Assert.Contains("authorization", string.Join(",", respuesta.Headers.GetValues("Access-Control-Allow-Headers")), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ConCors_LosPedidosSiguenExigiendoSesion()
        {
            using var host = await HostConCorsAsync();
            var pedido = new HttpRequestMessage(HttpMethod.Get, "/simaveh/Marcas");
            pedido.Headers.Add("Origin", OrigenFront);

            var respuesta = await host.GetTestClient().SendAsync(pedido, Ct);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }

        [Theory]
        [InlineData("*")]
        [InlineData("https://simaveh.ejemplo.com/")]
        [InlineData("https://simaveh.ejemplo.com/app")]
        [InlineData("simaveh.ejemplo.com")]
        [InlineData("ftp://simaveh.ejemplo.com")]
        public async Task OrigenInvalido_LaApiNoArranca(string origen)
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string>
                {
                    [Clave(OpcionesCors.Seccion, nameof(OpcionesCors.Origenes), 0)] = origen
                }));

            Assert.Contains(error.Failures, f => f.Contains($"tiene un origen invalido: '{origen}'"));
        }

        #endregion

        #region Encabezados reenviados

        private const string Proxy = "10.0.0.1";

        private static Task<IHost> HostConLimiteAsync(Dictionary<string, string> configuracion)
        {
            configuracion[$"{OpcionesLimiteLogin.Seccion}:{nameof(OpcionesLimiteLogin.Intentos)}"] = "1";
            return HostDePrueba.CrearAsync(configuracion);
        }

        /// <summary>
        /// Intento de login (fallido) desde una IP, con un X-Forwarded-For opcional. Devuelve el codigo HTTP.
        /// </summary>
        private static async Task<int> LoginDesdeAsync(IHost host, string ipRemota, string reenviadaPor = null)
        {
            var contexto = await host.GetTestServer().SendAsync(c =>
            {
                c.Connection.RemoteIpAddress = IPAddress.Parse(ipRemota);
                c.Request.Method = HttpMethods.Post;
                c.Request.Path = "/auth/login";
                c.Request.ContentType = "application/json";
                c.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("""{"usuario":"no-existe","password":"incorrecta"}"""));
                if (reenviadaPor != null)
                {
                    c.Request.Headers["X-Forwarded-For"] = reenviadaPor;
                }
            }, Ct);
            return contexto.Response.StatusCode;
        }

        [Fact]
        public async Task SinProxiesConfigurados_ElLimiteUsaLaIpDeLaConexion()
        {
            using var host = await HostConLimiteAsync([]);

            await LoginDesdeAsync(host, Proxy, "203.0.113.1");

            //El encabezado se ignora: para la API, los dos clientes son el proxy.
            Assert.Equal(StatusCodes.Status429TooManyRequests, await LoginDesdeAsync(host, Proxy, "203.0.113.2"));
        }

        [Fact]
        public async Task DesdeUnProxyConocido_ElLimiteUsaLaIpDelCliente()
        {
            using var host = await HostConLimiteAsync(new() { [Clave(OpcionesProxy.Seccion, nameof(OpcionesProxy.Conocidos), 0)] = Proxy });

            Assert.Equal(StatusCodes.Status401Unauthorized, await LoginDesdeAsync(host, Proxy, "203.0.113.1"));
            Assert.Equal(StatusCodes.Status401Unauthorized, await LoginDesdeAsync(host, Proxy, "203.0.113.2"));
            Assert.Equal(StatusCodes.Status429TooManyRequests, await LoginDesdeAsync(host, Proxy, "203.0.113.1"));
        }

        [Fact]
        public async Task DesdeUnaRedConfigurada_ElLimiteUsaLaIpDelCliente()
        {
            using var host = await HostConLimiteAsync(new() { [Clave(OpcionesProxy.Seccion, nameof(OpcionesProxy.Redes), 0)] = "10.0.0.0/8" });

            Assert.Equal(StatusCodes.Status401Unauthorized, await LoginDesdeAsync(host, "10.1.2.3", "203.0.113.1"));
            Assert.Equal(StatusCodes.Status401Unauthorized, await LoginDesdeAsync(host, "10.9.9.9", "203.0.113.2"));
        }

        [Fact]
        public async Task DesdeUnaIpQueNoEsProxy_ElEncabezadoSeIgnora()
        {
            using var host = await HostConLimiteAsync(new() { [Clave(OpcionesProxy.Seccion, nameof(OpcionesProxy.Conocidos), 0)] = Proxy });

            //Un cliente directo no puede hacerse pasar por otro agregando el encabezado.
            await LoginDesdeAsync(host, "198.51.100.7", "203.0.113.1");
            Assert.Equal(StatusCodes.Status429TooManyRequests, await LoginDesdeAsync(host, "198.51.100.7", "203.0.113.2"));
        }

        [Fact]
        public async Task UnaIpAgregadaPorElCliente_NoSeToma()
        {
            using var host = await HostConLimiteAsync(new() { [Clave(OpcionesProxy.Seccion, nameof(OpcionesProxy.Conocidos), 0)] = Proxy });

            //El proxy agrega al final la IP real (203.0.113.9); la primera la invento el cliente.
            await LoginDesdeAsync(host, Proxy, "192.0.2.1, 203.0.113.9");
            Assert.Equal(StatusCodes.Status429TooManyRequests, await LoginDesdeAsync(host, Proxy, "192.0.2.2, 203.0.113.9"));
        }

        [Theory]
        [InlineData(nameof(OpcionesProxy.Conocidos), "proxy.local", "tiene una direccion IP invalida: 'proxy.local'")]
        [InlineData(nameof(OpcionesProxy.Redes), "10.0.0.0", "tiene una red invalida: '10.0.0.0'")]
        [InlineData(nameof(OpcionesProxy.Redes), "10.0.0.0/40", "tiene una red invalida: '10.0.0.0/40'")]
        public async Task ProxyInvalido_LaApiNoArranca(string opcion, string valor, string mensaje)
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string> { [Clave(OpcionesProxy.Seccion, opcion, 0)] = valor }));

            Assert.Contains(error.Failures, f => f.Contains(mensaje));
        }

        #endregion

        #region Logs

        /// <summary>
        /// Archivo de cada destino de nlog.config (el que copia la API a su salida), con la configuracion dada.
        /// </summary>
        private static Dictionary<string, string> ArchivosDeLog(Dictionary<string, string> configuracion)
        {
            var config = new ConfigurationBuilder().AddInMemoryCollection(configuracion).Build();
            var fabrica = new LogFactory();
            fabrica.Setup()
                .SetupExtensions(e => e.RegisterNLogWeb().RegisterConfigSettings(config))
                .LoadConfigurationFromFile(Path.Combine(AppContext.BaseDirectory, "nlog.config"));
            var evento = LogEventInfo.CreateNullEvent();
            return fabrica.Configuration.AllTargets.OfType<FileTarget>()
                .ToDictionary(t => t.Name, t => Path.GetFullPath(t.FileName.Render(evento)));
        }

        [Fact]
        public void Logs_PorDefecto_VanALaCarpetaLogsJuntoALaApi()
        {
            var archivos = ArchivosDeLog([]);

            var carpeta = Path.Combine(AppContext.BaseDirectory, "logs");
            Assert.Equal(Path.Combine(carpeta, "SMV_LogFile.log"), archivos["allfile"]);
            Assert.Equal(Path.Combine(carpeta, "SMV_OWN_LogFile.log"), archivos["ownFile-web"]);
        }

        [Fact]
        public void Logs_ConCarpetaConfigurada_VanAEsaCarpeta()
        {
            var carpeta = Path.Combine(Path.GetTempPath(), "simaveh-logs");

            var archivos = ArchivosDeLog(new() { ["Logs:Carpeta"] = carpeta });

            Assert.Equal(Path.Combine(carpeta, "SMV_LogFile.log"), archivos["allfile"]);
            Assert.Equal(Path.Combine(carpeta, "SMV_OWN_LogFile.log"), archivos["ownFile-web"]);
        }

        #endregion
    }
}
