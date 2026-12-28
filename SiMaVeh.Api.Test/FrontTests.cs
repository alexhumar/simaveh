using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Operacion;
using SiMaVeh.Api.Test.Helpers;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Front servido por la API (<see cref="RutasFrontMiddleware"/>): solo si esta compilado en wwwroot, y sin tapar las
    /// rutas de la API.
    /// </summary>
    public sealed class FrontTests : IDisposable
    {
        private const string Pagina = "<!doctype html><title>Front de prueba</title>";
        private const string Script = "main-ABC123.js";

        private readonly string raizWeb = Directory.CreateTempSubdirectory("simaveh-front-").FullName;

        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        public FrontTests()
        {
            File.WriteAllText(Path.Combine(raizWeb, UriConstants.PaginaFront), Pagina);
            File.WriteAllText(Path.Combine(raizWeb, Script), "console.log('front');");
        }

        public void Dispose() => Directory.Delete(raizWeb, recursive: true);

        private Task<IHost> HostConFrontAsync() => HostDePrueba.CrearAsync(raizWeb: raizWeb);

        [Theory]
        [InlineData("/")]
        [InlineData("/index.html")]
        [InlineData("/login")]
        [InlineData("/marcas")]
        [InlineData("/marcas/1/editar")]
        [InlineData("/monedas/ARS")]
        [InlineData("/administracion/cuentas")]
        [InlineData("/mantenimientos")]
        public async Task ConFront_LasPantallasRespondenLaPagina_SinSesion(string ruta)
        {
            using var host = await HostConFrontAsync();

            var respuesta = await host.GetTestClient().GetAsync(ruta, Ct);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal("text/html", respuesta.Content.Headers.ContentType.MediaType);
            Assert.Equal(Pagina, await respuesta.Content.ReadAsStringAsync(Ct));
            //Siempre se revalida: despues de actualizar, el navegador toma la version nueva.
            Assert.True(respuesta.Headers.CacheControl.NoCache);
        }

        [Fact]
        public async Task ConFront_LosArchivosSeSirven_YUnoInexistenteNoRespondeLaPagina()
        {
            using var host = await HostConFrontAsync();
            var cliente = host.GetTestClient();

            var script = await cliente.GetAsync($"/{Script}", Ct);
            var inexistente = await cliente.GetAsync("/main-VIEJO.js", Ct);

            Assert.Equal(HttpStatusCode.OK, script.StatusCode);
            Assert.Equal("text/javascript", script.Content.Headers.ContentType.MediaType);
            Assert.False(inexistente.IsSuccessStatusCode);
        }

        [Fact]
        public async Task ConFront_LasRutasDeLaApiSiguenIgual()
        {
            using var host = await HostConFrontAsync();
            var anonimo = host.GetTestClient();
            var usuario = await host.ClienteConAsync(Roles.Usuario);

            var version = await anonimo.GetAsync("/version", Ct);

            Assert.Equal("application/json", version.Content.Headers.ContentType.MediaType);
            Assert.Equal(HttpStatusCode.Unauthorized, (await anonimo.GetAsync("/simaveh/Marcas", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await usuario.GetAsync("/simaveh/NoExiste", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await usuario.GetAsync("/auth/no-existe", Ct)).StatusCode);
        }

        [Fact]
        public async Task ConFront_SoloLasLecturasVanALaPagina()
        {
            using var host = await HostConFrontAsync();

            var respuesta = await host.GetTestClient().PostAsync("/marcas", new StringContent(string.Empty), Ct);

            Assert.False(respuesta.IsSuccessStatusCode);
        }

        [Fact]
        public async Task SinFront_LaRaizNoRespondeUnaPagina()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = await host.ClienteConAsync(Roles.Usuario);

            Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync("/", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync("/marcas", Ct)).StatusCode);
        }

        /// <summary>
        /// Un endpoint nuevo fuera de los prefijos quedaria tapado por el front: hay que sumarlo a PrefijosApi.
        /// </summary>
        [Fact]
        public async Task TodasLasRutasDeLaApi_EstanEnLosPrefijosReservados()
        {
            using var host = await HostDePrueba.CrearAsync();

            var rutas = host.Services.GetServices<EndpointDataSource>()
                .SelectMany(origen => origen.Endpoints)
                .OfType<RouteEndpoint>()
                .Select(endpoint => endpoint.RoutePattern.RawText.TrimStart('/'))
                .ToList();
            var fuera = rutas
                .Where(ruta => !Path.HasExtension(ruta) && !UriConstants.PrefijosApi.Contains(ruta.Split('/')[0]))
                .ToList();

            Assert.Contains(UriConstants.Version, rutas);
            Assert.Empty(fuera);
        }
    }
}
