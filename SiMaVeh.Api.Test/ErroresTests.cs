using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.ErrorManagement.Middlewares;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Api.Utils.Interfaces;
using System;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Manejo de las excepciones no controladas (<see cref="ResponseExceptionMiddleware"/>).
    /// </summary>
    public class ErroresTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private sealed class VersionQueFalla : IInformacionVersion
        {
            public string Aplicacion => throw new InvalidOperationException("Falla de prueba");
            public string Version => throw new InvalidOperationException("Falla de prueba");
            public string Build => throw new InvalidOperationException("Falla de prueba");
        }

        private sealed class RespuestaIniciada : HttpResponseFeature
        {
            public override bool HasStarted => true;
        }

        private static ResponseExceptionMiddleware Middleware(RequestDelegate next) =>
            new(next, NullLogger<ResponseExceptionMiddleware>.Instance);

        [Fact]
        public async Task ErrorInesperado_Responde500ConLaListaDeMensajesEnJson()
        {
            using var host = await HostDePrueba.CrearAsync(servicios: s => s.AddTransient<IInformacionVersion, VersionQueFalla>());

            var respuesta = await host.GetTestClient().GetAsync("/version", Ct);

            Assert.Equal(HttpStatusCode.InternalServerError, respuesta.StatusCode);
            Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct));
            Assert.Equal([MensajesApi.ErrorInesperado], json.RootElement.Deserialize<string[]>());
            //El detalle de la excepcion queda en el log, no en la respuesta.
            Assert.DoesNotContain("Falla de prueba", json.RootElement.GetRawText());
        }

        [Fact]
        public async Task PedidoCanceladoPorElCliente_NoRespondeError()
        {
            using var cancelacion = new CancellationTokenSource();
            await cancelacion.CancelAsync();
            var contexto = new DefaultHttpContext { RequestAborted = cancelacion.Token };

            await Middleware(_ => throw new OperationCanceledException()).InvokeAsync(contexto);

            Assert.Equal(StatusCodes.Status200OK, contexto.Response.StatusCode);
        }

        [Fact]
        public async Task CancelacionSinPedidoCancelado_EsUnError()
        {
            var contexto = new DefaultHttpContext();

            await Middleware(_ => throw new OperationCanceledException()).InvokeAsync(contexto);

            Assert.Equal(StatusCodes.Status500InternalServerError, contexto.Response.StatusCode);
        }

        [Fact]
        public async Task RespuestaYaIniciada_RelanzaLaExcepcion()
        {
            var contexto = new DefaultHttpContext();
            contexto.Features.Set<IHttpResponseFeature>(new RespuestaIniciada());

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                Middleware(_ => throw new InvalidOperationException("Falla de prueba")).InvokeAsync(contexto));
        }
    }
}
