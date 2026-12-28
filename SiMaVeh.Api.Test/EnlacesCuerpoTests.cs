using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OData.Edm;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Model.Interfaces;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.Domain.Models;
using SiMaVeh.Domain.Validators;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Altas y ediciones atomicas (decision del 2026-12-26): las relaciones simples van en el cuerpo como enlaces
    /// (Navegacion@odata.bind) y se guardan junto con la entidad. Un enlace invalido, inexistente o ajeno, o una entidad
    /// resultante invalida, no guarda nada.
    /// </summary>
    public class EnlacesCuerpoTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static string Enlace(string ruta) => $"http://localhost{Url(ruta)}";

        private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        private static Task<HttpResponseMessage> PatchAsync(HttpClient cliente, string ruta, string json) =>
            cliente.SendAsync(new HttpRequestMessage(HttpMethod.Patch, Url(ruta)) { Content = Json(json) }, Ct);

        private static async Task<string[]> MensajesAsync(HttpResponseMessage respuesta) =>
            JsonSerializer.Deserialize<string[]>(await respuesta.Content.ReadAsStringAsync(Ct));

        private static async Task<T> CrearAsync<T>(IHost host, Func<SiMaVehContext, T> crear) where T : class
        {
            return await host.EnDominioAsync(async ctx =>
            {
                var entidad = crear(ctx);
                await ctx.SaveChangesAsync(Ct);
                return entidad;
            });
        }

        #region Altas

        [Fact]
        public async Task Post_ConEnlaces_CreaLaEntidadConSusRelaciones()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var pais = await CrearAsync(host, ctx => ctx.Add(new Pais { Nombre = "Argentina" }).Entity);

            var respuesta = await admin.PostAsync(Url("Provincias"),
                Json($"{{\"Nombre\":\"Cordoba\",\"Pais@odata.bind\":\"{Enlace($"Paises({pais.Id})")}\"}}"), Ct);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            Assert.Equal(pais.Id, await host.EnDominioAsync(ctx => ctx.Provincias.Where(p => p.Nombre == "Cordoba").Select(p => p.Pais.Id).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Post_DosRelacionesAlMismoTipo_UsaElMetodoDeCadaUna()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            await CrearAsync(host, ctx =>
            {
                ctx.AddRange(new Moneda { Id = "ARS", Nombre = "Peso" }, new Moneda { Id = "USD", Nombre = "Dolar" });
                return ctx;
            });
            string Cuerpo(string origen, string destino) =>
                $"{{\"CoeficienteCambio\":1000,\"Fecha\":\"2026-01-01T00:00:00Z\"," +
                $"\"MonedaOrigen@odata.bind\":\"{Enlace($"Monedas('{origen}')")}\",\"MonedaDestino@odata.bind\":\"{Enlace($"Monedas('{destino}')")}\"}}";

            var iguales = await admin.PostAsync(Url("TiposCambio"), Json(Cuerpo("USD", "USD")), Ct);
            var distintas = await admin.PostAsync(Url("TiposCambio"), Json(Cuerpo("USD", "ARS")), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, iguales.StatusCode);
            Assert.Equal([ValidadorTipoCambio.MensajeMonedasIguales], await MensajesAsync(iguales));
            Assert.Equal(HttpStatusCode.Created, distintas.StatusCode);
            var guardado = await host.EnDominioAsync(ctx => ctx.TiposCambio.Select(t => new { Origen = t.MonedaOrigen.Id, Destino = t.MonedaDestino.Id }).SingleAsync(Ct));
            Assert.Equal(("USD", "ARS"), (guardado.Origen, guardado.Destino));
        }

        [Theory]
        [InlineData("Marcas(1)", MensajesApi.EnlaceCuerpoInvalido)]
        [InlineData("Paises", MensajesApi.EnlaceCuerpoInvalido)]
        [InlineData("Paises(999)", MensajesApi.EnlaceCuerpoInexistente)]
        public async Task Post_ConEnlaceInvalidoOInexistente_Responde400YNoCreaNada(string ruta, string mensaje)
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            await CrearAsync(host, ctx => ctx.Add(new Marca { Id = 1, Nombre = "Marca" }).Entity);

            var respuesta = await admin.PostAsync(Url("Provincias"),
                Json($"{{\"Nombre\":\"Cordoba\",\"Pais@odata.bind\":\"{Enlace(ruta)}\"}}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([string.Format(mensaje, nameof(Provincia.Pais))], await MensajesAsync(respuesta));
            Assert.False(await host.EnDominioAsync(ctx => ctx.Provincias.AnyAsync(Ct)));
        }

        [Fact]
        public async Task Post_ReglaQueDependeDeLaRelacion_SeControlaConElEnlace()
        {
            //El DNI depende del tipo de documento: con el tipo en el mismo pedido, se controla en el alta.
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var dni = await CrearAsync(host, ctx => ctx.Add(new TipoDocumento { Nombre = "DNI" }).Entity);
            string Cuerpo(string numero) =>
                $"{{\"Nombre\":\"Ana\",\"Apellido\":\"Gomez\",\"NumeroDocumento\":\"{numero}\",\"TipoDocumento@odata.bind\":\"{Enlace($"TiposDocumento({dni.Id})")}\"}}";

            var invalido = await admin.PostAsync(Url("Usuarios"), Json(Cuerpo("AB123456")), Ct);
            var valido = await admin.PostAsync(Url("Usuarios"), Json(Cuerpo("30111222")), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, invalido.StatusCode);
            Assert.Equal([ValidadorPersona.MensajeDni], await MensajesAsync(invalido));
            Assert.Equal(HttpStatusCode.Created, valido.StatusCode);
            Assert.Equal(1, await host.EnDominioAsync(ctx => ctx.Usuarios.CountAsync(u => u.Apellido == "Gomez", Ct)));
        }

        [Fact]
        public async Task Post_DatoRepetidoConElPadreDelEnlace_Responde400YNoCreaNada()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var pais = await CrearAsync(host, ctx => ctx.Add(new Pais { Nombre = "Argentina" }.Agregar(new Provincia { Nombre = "Cordoba" })).Entity);

            var respuesta = await admin.PostAsync(Url("Provincias"),
                Json($"{{\"Nombre\":\"CORDOBA\",\"Pais@odata.bind\":\"{Enlace($"Paises({pais.Id})")}\"}}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(["Ya existe una provincia con el nombre 'CORDOBA' en ese país."], await MensajesAsync(respuesta));
            Assert.Equal(1, await host.EnDominioAsync(ctx => ctx.Provincias.CountAsync(Ct)));
        }

        [Fact]
        public async Task PostDesdeElPadre_ConEnlaces_CreaElHijoConSusRelaciones()
        {
            using var host = await HostDePrueba.CrearAsync();
            var usuarioId = await host.CrearUsuarioAsync();
            using var usuario = await host.ClienteConAsync(usuarioId, Roles.Usuario);
            var auto = await host.EnDominioAsync(async ctx =>
            {
                ctx.Add(new Moneda { Id = "ARS", Nombre = "Peso" });
                var a = ctx.Add(new Automovil { Patente = "AB123CD", NumeroChasis = "CH1", AnioFabricacion = 2020 }
                    .Cambiar(await ctx.Usuarios.SingleAsync(u => u.Id == usuarioId, Ct))).Entity;
                await ctx.SaveChangesAsync(Ct);
                return a;
            });

            var respuesta = await usuario.PostAsync(Url($"Automoviles({auto.Id})/ServiciosReparadores"),
                Json($"{{\"FechaInicio\":\"2026-01-01T10:00:00Z\",\"FechaFin\":\"2026-01-01T12:00:00Z\",\"MontoManoObra\":100,\"KilometrajeVehiculo\":1000," +
                     $"\"MonedaMontoManoObra@odata.bind\":\"{Enlace("Monedas('ARS')")}\"}}"), Ct);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            var servicio = await host.EnDominioAsync(ctx => ctx.ServiciosReparadores
                .Select(s => new { Vehiculo = s.Vehiculo.Id, Moneda = s.MonedaMontoManoObra.Id }).SingleAsync(Ct));
            Assert.Equal((auto.Id, "ARS"), (servicio.Vehiculo, servicio.Moneda));
        }

        #endregion

        #region Ediciones

        [Fact]
        public async Task Patch_ConEnlace_CambiaLosValoresYLaRelacionJuntos()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (provincia, otroPais) = await host.EnDominioAsync(async ctx =>
            {
                var p = new Provincia { Nombre = "Cordoba" };
                ctx.Add(new Pais { Nombre = "Argentina" }.Agregar(p));
                var o = ctx.Add(new Pais { Nombre = "Uruguay" }).Entity;
                await ctx.SaveChangesAsync(Ct);
                return (p, o);
            });

            var invalido = await PatchAsync(admin, $"Provincias({provincia.Id})", $"{{\"Nombre\":\"Otra\",\"Pais@odata.bind\":\"{Enlace("Paises(999)")}\"}}");
            var valido = await PatchAsync(admin, $"Provincias({provincia.Id})", $"{{\"Nombre\":\"Rivera\",\"Pais@odata.bind\":\"{Enlace($"Paises({otroPais.Id})")}\"}}");

            Assert.Equal(HttpStatusCode.BadRequest, invalido.StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, valido.StatusCode);
            var guardada = await host.EnDominioAsync(ctx => ctx.Provincias.Select(p => new { p.Nombre, Pais = p.Pais.Id }).SingleAsync(Ct));
            Assert.Equal(("Rivera", otroPais.Id), (guardada.Nombre, guardada.Pais));
        }

        [Fact]
        public async Task Put_ConEnlace_ReemplazaLosValoresYAsignaLaRelacion()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (grupo, marca) = await host.EnDominioAsync(async ctx =>
            {
                var g = ctx.Add(new GrupoModelo { Nombre = "Grupo" }).Entity;
                var m = ctx.Add(new Marca { Nombre = "Marca" }).Entity;
                await ctx.SaveChangesAsync(Ct);
                return (g, m);
            });

            var respuesta = await admin.PutAsync(Url($"GruposModelo({grupo.Id})"),
                Json($"{{\"Id\":{grupo.Id},\"Nombre\":\"Grupo 2\",\"Marca@odata.bind\":\"{Enlace($"Marcas({marca.Id})")}\"}}"), Ct);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
            var guardado = await host.EnDominioAsync(ctx => ctx.GruposModelo.Select(g => new { g.Nombre, Marca = g.Marca.Id }).SingleAsync(Ct));
            Assert.Equal(("Grupo 2", marca.Id), (guardado.Nombre, guardado.Marca));
        }

        [Fact]
        public async Task Put_ValidaLaEntidadResultanteConLasRelacionesQueYaTenia()
        {
            //El PUT trae los valores simples; el tipo de documento ya estaba. Antes se validaba solo el cuerpo.
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var usuario = await CrearAsync(host, ctx => ctx.Add(new Usuario { Nombre = "Ana", Apellido = "Gomez", NumeroDocumento = "30111222" }
                .Cambiar(ctx.Add(new TipoDocumento { Nombre = "DNI" }).Entity)).Entity);

            var respuesta = await admin.PutAsync(Url($"Usuarios({usuario.Id})"),
                Json($"{{\"Id\":{usuario.Id},\"Nombre\":\"Ana\",\"Apellido\":\"Gomez\",\"NumeroDocumento\":\"30.111.222\"}}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([ValidadorPersona.MensajeDni], await MensajesAsync(respuesta));
        }

        #endregion

        #region Propiedad

        [Fact]
        public async Task Usuario_NoEnlazaAOtraPersonaNiADatosAjenos()
        {
            using var host = await HostDePrueba.CrearAsync();
            var anaId = await host.CrearUsuarioAsync("Ana");
            var betoId = await host.CrearUsuarioAsync("Beto");
            using var ana = await host.ClienteConAsync(anaId, Roles.Usuario);
            var (autoAna, autoBeto, servicioAna) = await host.EnDominioAsync(async ctx =>
            {
                var a = new Automovil { Patente = "AAA111", NumeroChasis = "CH1", AnioFabricacion = 2020 }.Cambiar(await ctx.Usuarios.SingleAsync(u => u.Id == anaId, Ct));
                var b = new Automovil { Patente = "BBB222", NumeroChasis = "CH2", AnioFabricacion = 2020 }.Cambiar(await ctx.Usuarios.SingleAsync(u => u.Id == betoId, Ct));
                var s = new ServicioReparador { FechaInicio = new DateTime(2026, 1, 1), FechaFin = new DateTime(2026, 1, 2), KilometrajeVehiculo = 10 };
                ((Automovil)a).Agregar(s);
                ctx.AddRange(a, b);
                await ctx.SaveChangesAsync(Ct);
                return (a.Id, b.Id, s.Id);
            });

            //El dueno de un automovil nuevo solo puede ser el propio Usuario.
            var autoDeOtro = await ana.PostAsync(Url("Automoviles"),
                Json($"{{\"Patente\":\"CCC333\",\"NumeroChasis\":\"CH3\",\"AnioFabricacion\":2021,\"Usuario@odata.bind\":\"{Enlace($"Usuarios({betoId})")}\"}}"), Ct);
            //Un servicio propio no pasa a un automovil ajeno: para Ana, ese automovil no existe.
            var servicioAAjeno = await PatchAsync(ana, $"ServiciosReparadores({servicioAna})",
                $"{{\"Vehiculo@odata.bind\":\"{Enlace($"Automoviles({autoBeto})")}\"}}");

            Assert.Equal(HttpStatusCode.BadRequest, autoDeOtro.StatusCode);
            Assert.Equal([string.Format(MensajesApi.EnlaceCuerpoInexistente, nameof(Vehiculo.Usuario))], await MensajesAsync(autoDeOtro));
            Assert.Equal(HttpStatusCode.BadRequest, servicioAAjeno.StatusCode);
            Assert.Equal([string.Format(MensajesApi.EnlaceCuerpoInexistente, nameof(ServicioReparador.Vehiculo))], await MensajesAsync(servicioAAjeno));
            Assert.False(await host.EnDominioAsync(ctx => ctx.Automoviles.IgnoreQueryFilters().AnyAsync(a => a.Patente == "CCC333", Ct)));
            Assert.Equal(autoAna, await host.EnDominioAsync(ctx => ctx.ServiciosReparadores.IgnoreQueryFilters().Where(s => s.Id == servicioAna).Select(s => s.Vehiculo.Id).SingleAsync(Ct)));
        }

        #endregion

        #region Relaciones asignables

        [Fact]
        public async Task RelacionesAsignables_SonLasNavegacionesSimplesDeCadaEntitySet()
        {
            //Las mismas que admite el PUT de $ref: el contrato las publica para los dos.
            using var host = await HostDePrueba.CrearAsync();
            var edm = host.Services.GetRequiredService<IEdmModel>();
            var resolutor = host.Services.GetRequiredService<IResolutorRelaciones>();

            foreach (var conjunto in edm.EntityContainer.EntitySets())
            {
                var tipo = conjunto.EntityType;
                var clr = typeof(Marca).Assembly.GetType(tipo.FullName(), throwOnError: true);
                var simples = tipo.NavigationProperties().Where(n => !n.Type.IsCollection()).Select(n => n.Name).OrderBy(n => n, StringComparer.Ordinal);

                Assert.Equal(simples, resolutor.Asignables(clr));
            }
        }

        #endregion
    }
}
