using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.ErrorManagement.Middlewares;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Api.Utils.Interfaces;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Manejo de las excepciones no controladas (<see cref="ResponseExceptionMiddleware"/>) y formato de los 400.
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
        public async Task ViolacionDeClaveForanea_Responde409ConElMensaje()
        {
            //Lo que lanza EF con Npgsql al borrar un registro referenciado (la base InMemory de los tests no tiene claves foraneas).
            var violacion = new DbUpdateException("Falla de prueba",
                new PostgresException("Falla de prueba", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation));
            var contexto = new DefaultHttpContext();
            contexto.Response.Body = new MemoryStream();

            await Middleware(_ => throw violacion).InvokeAsync(contexto);

            Assert.Equal(StatusCodes.Status409Conflict, contexto.Response.StatusCode);
            contexto.Response.Body.Position = 0;
            Assert.Equal([MensajesApi.RegistroEnUso], await JsonSerializer.DeserializeAsync<string[]>(contexto.Response.Body, cancellationToken: Ct));
        }

        [Fact]
        public async Task OtroErrorDeLaBase_SigueSiendo500()
        {
            var otro = new DbUpdateException("Falla de prueba",
                new PostgresException("Falla de prueba", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation));
            var contexto = new DefaultHttpContext();

            await Middleware(_ => throw otro).InvokeAsync(contexto);

            Assert.Equal(StatusCodes.Status500InternalServerError, contexto.Response.StatusCode);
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

        #region Formato del 400

        public static TheoryData<string, string, string, string> PedidosInvalidos => new()
        {
            //Nombre del caso, metodo, ruta y cuerpo (null: sin cuerpo).
            { "POST invalido", "POST", "/simaveh/Marcas", "{\"Nombre\":\"\"}" },
            { "Cuerpo mal formado", "POST", "/simaveh/Marcas", "{\"Nombre\":" },
            { "Propiedad desconocida", "POST", "/simaveh/Marcas", "{\"NoExiste\":1}" },
            { "Relacion en el cuerpo", "POST", "/simaveh/Paises", "{\"Nombre\":\"P\",\"Provincias\":[{\"Nombre\":\"P\"}]}" },
            { "PATCH de la clave", "PATCH", "/simaveh/Marcas(1)", "{\"Id\":5}" },
            { "PUT con otra clave", "PUT", "/simaveh/Marcas(1)", "{\"Id\":2,\"Nombre\":\"Otra\"}" },
            { "Enlace de $ref invalido", "PUT", "/simaveh/Provincias(1)/Pais/$ref", "{\"@odata.id\":\"http://localhost/simaveh/Marcas\"}" },
            { "$filter invalido", "GET", "/simaveh/Marcas?$filter=NoExiste eq 1", null },
            { "$top invalido", "GET", "/simaveh/Marcas?$top=abc", null },
            { "$orderby invalido", "GET", "/simaveh/Marcas?$orderby=NoExiste", null },
            { "/auth invalido", "POST", "/auth/cuentas", "{}" }
        };

        /// <summary>
        /// Todo 400 responde la lista de mensajes en JSON plano (sin el envoltorio de OData ni detalle interno), en las
        /// rutas OData y fuera de ellas.
        /// </summary>
        [Theory]
        [MemberData(nameof(PedidosInvalidos))]
        public async Task PedidoInvalido_Responde400ConUnaListaDeMensajes(string caso, string metodo, string ruta, string cuerpo)
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            using var pedido = new HttpRequestMessage(new HttpMethod(metodo), ruta);
            if (cuerpo != null)
            {
                pedido.Content = new StringContent(cuerpo, Encoding.UTF8, "application/json");
            }

            var respuesta = await admin.SendAsync(pedido, Ct);

            Assert.True(respuesta.StatusCode == HttpStatusCode.BadRequest, caso);
            Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);
            Assert.DoesNotContain(respuesta.Content.Headers.ContentType.Parameters, p => p.Name.StartsWith("odata", StringComparison.OrdinalIgnoreCase));
            var texto = await respuesta.Content.ReadAsStringAsync(Ct);
            Assert.DoesNotContain("stacktrace", texto, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Exception", texto);
            using var json = JsonDocument.Parse(texto);
            Assert.Equal(JsonValueKind.Array, json.RootElement.ValueKind);
            var mensajes = json.RootElement.Deserialize<string[]>();
            Assert.NotEmpty(mensajes);
            Assert.All(mensajes, m => Assert.False(string.IsNullOrWhiteSpace(m)));
        }

        [Fact]
        public async Task EnlaceDeRefInvalido_ExplicaElMotivoConTildesSinEscapar()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var respuesta = await admin.PutAsync("/simaveh/Provincias(1)/Pais/$ref",
                new StringContent("{\"@odata.id\":\"http://localhost/simaveh/Marcas\"}", Encoding.UTF8, "application/json"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            var texto = await respuesta.Content.ReadAsStringAsync(Ct);
            Assert.Contains("relación", texto);
            Assert.Equal([MensajesApi.EnlaceInvalido], JsonSerializer.Deserialize<string[]>(texto));
        }

        [Fact]
        public async Task OpcionDeConsultaInvalida_RespondeSoloElMensajeDeOData()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var respuesta = await admin.GetAsync("/simaveh/Marcas?$filter=NoExiste eq 1", Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            var mensaje = Assert.Single(JsonSerializer.Deserialize<string[]>(await respuesta.Content.ReadAsStringAsync(Ct)));
            Assert.Contains("NoExiste", mensaje);
        }

        [Fact]
        public async Task PutConOtraClave_ExplicaElMotivo()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var respuesta = await admin.PutAsync("/simaveh/Marcas(1)",
                new StringContent("{\"Id\":2,\"Nombre\":\"Otra\"}", Encoding.UTF8, "application/json"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([MensajesApi.ClaveNoCoincide], JsonSerializer.Deserialize<string[]>(await respuesta.Content.ReadAsStringAsync(Ct)));
        }

        #endregion
    }
}