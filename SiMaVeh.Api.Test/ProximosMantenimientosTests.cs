using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SiMaVeh.Api.Avisos;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// GET /mantenimientos-proximos de punta a punta por HTTP: propiedad, orden, formato y opciones.
    /// </summary>
    /// <remarks>
    /// Escenario: Ana y Beto (Usuarios), cada uno con un automovil del mismo modelo, que recomienda un filtro con una
    /// periodicidad default de 10.000 km (sin plazo de tiempo) y nunca se reemplazo. El auto de Ana tiene 9.500 km
    /// (proximo: faltan 500) y el de Beto, 12.000 (vencido hace 2.000).
    /// </remarks>
    public class ProximosMantenimientosTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private const string Url = "/" + UriConstants.ProximosMantenimientos;

        private sealed class Escenario
        {
            public IHost Host;
            public HttpClient Ana, Beto, Admin;
            public long AutoAna, AutoBeto, Filtro;
        }

        private static async Task<Escenario> EscenarioAsync()
        {
            var e = new Escenario { Host = await HostDePrueba.CrearAsync() };
            var usuarioAna = await e.Host.CrearUsuarioAsync("Ana");
            var usuarioBeto = await e.Host.CrearUsuarioAsync("Beto");

            await e.Host.EnDominioAsync(async ctx =>
            {
                var modelo = new ModeloVehiculo { Version = "1.6" };
                var filtro = new Repuesto { CodigoIdentificador = "FA-1" };
                filtro.Cambiar(new Pieza { Nombre = "Filtro de aire", Descripcion = "Filtro" });
                modelo.Agregar(filtro);
                new PeriodicidadMantenimiento { Kilometros = 10000, EsDefault = true }.Cambiar(filtro);
                ctx.AddRange(modelo, filtro);

                var autos = new List<Automovil>();
                foreach (var (usuarioId, kilometraje, patente) in new[] { (usuarioAna, 9500m, "AAA111"), (usuarioBeto, 12000m, "BBB222") })
                {
                    var usuario = await ctx.Usuarios.SingleAsync(u => u.Id == usuarioId, Ct);
                    var auto = new Automovil { Patente = patente, NumeroChasis = patente, AnioFabricacion = DateTime.Today.Year, Kilometraje = kilometraje };
                    auto.Cambiar(usuario).Cambiar(modelo);
                    ctx.Add(auto);
                    autos.Add(auto);
                }
                await ctx.SaveChangesAsync(Ct);

                (e.AutoAna, e.AutoBeto, e.Filtro) = (autos[0].Id, autos[1].Id, filtro.Id);
                return true;
            });

            e.Ana = await e.Host.ClienteConAsync(usuarioAna, Roles.Usuario);
            e.Beto = await e.Host.ClienteConAsync(usuarioBeto, Roles.Usuario);
            e.Admin = await e.Host.ClienteConAsync(Roles.Administrador);
            return e;
        }

        private static async Task<JsonElement[]> ListarAsync(HttpClient cliente, string consulta = "")
        {
            var respuesta = await cliente.GetAsync(Url + consulta, Ct);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            return [.. JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement.EnumerateArray()];
        }

        [Fact]
        public async Task Usuario_SoloVeLosDeSusVehiculos()
        {
            var e = await EscenarioAsync();

            var proximo = Assert.Single(await ListarAsync(e.Ana));

            Assert.Equal(e.AutoAna, proximo.GetProperty("vehiculoId").GetInt64());
            Assert.Equal("AAA111", proximo.GetProperty("vehiculo").GetString());
            Assert.Equal(e.Filtro, proximo.GetProperty("repuestoId").GetInt64());
            Assert.Equal("FA-1", proximo.GetProperty("repuesto").GetString());
            Assert.Equal("Filtro de aire", proximo.GetProperty("targetMantenimiento").GetString());
            Assert.Equal("Proximo", proximo.GetProperty("estado").GetString());
            Assert.True(proximo.GetProperty("sinHistorial").GetBoolean());
            Assert.Equal(10000, proximo.GetProperty("kilometrajeVencimiento").GetDecimal());
            Assert.Equal(500, proximo.GetProperty("kilometrosRestantes").GetDecimal());
            Assert.Equal(JsonValueKind.Null, proximo.GetProperty("fechaVencimiento").ValueKind);
            Assert.Equal(JsonValueKind.Null, proximo.GetProperty("fechaUltimoReemplazo").ValueKind);
        }

        [Fact]
        public async Task Administrador_VeTodos_OrdenadosPorUrgencia()
        {
            var e = await EscenarioAsync();

            var proximos = await ListarAsync(e.Admin);

            Assert.Equal([e.AutoBeto, e.AutoAna], proximos.Select(p => p.GetProperty("vehiculoId").GetInt64()));
            Assert.Equal(["Vencido", "Proximo"], proximos.Select(p => p.GetProperty("estado").GetString()));
        }

        [Fact]
        public async Task PorVehiculo_PropioResponde_AjenoOInexistenteDa404()
        {
            var e = await EscenarioAsync();

            Assert.Single(await ListarAsync(e.Beto, $"?vehiculoId={e.AutoBeto}"));
            Assert.Equal(HttpStatusCode.NotFound, (await e.Beto.GetAsync($"{Url}?vehiculoId={e.AutoAna}", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Admin.GetAsync($"{Url}?vehiculoId=999999", Ct)).StatusCode);
        }

        [Fact]
        public async Task CuentaSinUsuarioVinculado_NoVeNada()
        {
            var e = await EscenarioAsync();
            var sinVinculo = await e.Host.ClienteConAsync(Roles.Usuario);

            Assert.Empty(await ListarAsync(sinVinculo));
        }

        [Fact]
        public async Task SinSesion_Responde401()
        {
            using var host = await HostDePrueba.CrearAsync();

            Assert.Equal(HttpStatusCode.Unauthorized, (await host.GetTestClient().GetAsync(Url, Ct)).StatusCode);
        }

        [Fact]
        public async Task Umbrales_SeTomanDeLaConfiguracion()
        {
            //Con 400 km de anticipacion, a Ana le faltan 500: queda al dia.
            var e = new Escenario { Host = await HostDePrueba.CrearAsync(new Dictionary<string, string>
            {
                [$"{OpcionesAvisosMantenimiento.Seccion}:{nameof(OpcionesAvisosMantenimiento.KilometrosAnticipacion)}"] = "400"
            }) };
            var usuario = await e.Host.CrearUsuarioAsync();
            await e.Host.EnDominioAsync(async ctx =>
            {
                var modelo = new ModeloVehiculo { Version = "1.6" };
                var filtro = new Repuesto { CodigoIdentificador = "FA-1" };
                modelo.Agregar(filtro);
                new PeriodicidadMantenimiento { Kilometros = 10000, EsDefault = true }.Cambiar(filtro);
                var auto = new Automovil { Patente = "AAA111", NumeroChasis = "C", AnioFabricacion = DateTime.Today.Year, Kilometraje = 9500 };
                auto.Cambiar(await ctx.Usuarios.SingleAsync(u => u.Id == usuario, Ct)).Cambiar(modelo);
                ctx.AddRange(modelo, filtro, auto);
                return await ctx.SaveChangesAsync(Ct);
            });

            var proximo = Assert.Single(await ListarAsync(await e.Host.ClienteConAsync(usuario, Roles.Usuario)));

            Assert.Equal("AlDia", proximo.GetProperty("estado").GetString());
        }

        [Theory]
        [InlineData(nameof(OpcionesAvisosMantenimiento.KilometrosAnticipacion))]
        [InlineData(nameof(OpcionesAvisosMantenimiento.DiasAnticipacion))]
        public async Task OpcionesInvalidas_LaApiNoArranca(string opcion)
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string> { [$"{OpcionesAvisosMantenimiento.Seccion}:{opcion}"] = "-1" }));

            Assert.Contains(error.Failures, f => f.Contains($"'{OpcionesAvisosMantenimiento.Seccion}:{opcion}' no puede ser negativo."));
        }
    }
}
