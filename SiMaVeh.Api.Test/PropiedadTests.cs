using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Domain.Models;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Etapa 2 de roles, de punta a punta por HTTP: cada Usuario ve y gestiona solo lo suyo; el administrador, todo.
    /// </summary>
    /// <remarks>
    /// Escenario: Ana y Beto (Usuarios), cada uno con un automovil, un service en el mismo taller, un mantenimiento y un
    /// telefono; y un reparador con su telefono (publico).
    /// </remarks>
    public class PropiedadTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private sealed class Escenario
        {
            public IHost Host;
            public HttpClient Ana, Beto, Admin;
            public long UsuarioAna, UsuarioBeto, AutoAna, AutoBeto, ServiceAna, ServiceBeto, MantAna, MantBeto;
            public long TelAna, TelBeto, TelReparador, Taller;
        }

        private static async Task<Escenario> EscenarioAsync()
        {
            var e = new Escenario { Host = await HostDePrueba.CrearAsync() };
            e.UsuarioAna = await e.Host.CrearUsuarioAsync("Ana");
            e.UsuarioBeto = await e.Host.CrearUsuarioAsync("Beto");

            await e.Host.EnDominioAsync(async ctx =>
            {
                var taller = new EntidadReparadora { Nombre = "Taller" };
                var reparador = new Reparador { Nombre = "Rita", Apellido = "Reparadora", NumeroDocumento = "R1" };
                var telReparador = new Telefono { Numero = "333" };
                reparador.Agregar(telReparador);
                ctx.AddRange(taller, reparador);

                var datos = new (long UsuarioId, Automovil Auto, ServicioReparador Service, Mantenimiento Mant, Telefono Tel)[2];
                foreach (var (i, usuarioId) in new[] { (0, e.UsuarioAna), (1, e.UsuarioBeto) })
                {
                    var usuario = await ctx.Usuarios.SingleAsync(u => u.Id == usuarioId, Ct);
                    var tel = new Telefono { Numero = $"{100 + i}" };
                    usuario.Agregar(tel);
                    var auto = new Automovil { Patente = $"AAA{i:000}", NumeroChasis = $"C{i}", AnioFabricacion = 2020 };
                    auto.Cambiar(usuario);
                    var service = new ServicioReparador { FechaInicio = DateTime.Today, FechaFin = DateTime.Today, KilometrajeVehiculo = 1000 };
                    service.Cambiar((Vehiculo)auto).Cambiar(taller);
                    var mant = new Mantenimiento { MontoRecambio = 1 };
                    mant.Cambiar(service);
                    ctx.AddRange(auto, service, mant, tel);
                    datos[i] = (usuarioId, auto, service, mant, tel);
                }
                await ctx.SaveChangesAsync(Ct);

                (e.AutoAna, e.ServiceAna, e.MantAna, e.TelAna) = (datos[0].Auto.Id, datos[0].Service.Id, datos[0].Mant.Id, datos[0].Tel.Id);
                (e.AutoBeto, e.ServiceBeto, e.MantBeto, e.TelBeto) = (datos[1].Auto.Id, datos[1].Service.Id, datos[1].Mant.Id, datos[1].Tel.Id);
                (e.TelReparador, e.Taller) = (telReparador.Id, taller.Id);
                return true;
            });

            e.Ana = await e.Host.ClienteConAsync(e.UsuarioAna, Roles.Usuario);
            e.Beto = await e.Host.ClienteConAsync(e.UsuarioBeto, Roles.Usuario);
            e.Admin = await e.Host.ClienteConAsync(Roles.Administrador);
            return e;
        }

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static async Task<long[]> IdsAsync(HttpClient cliente, string ruta)
        {
            var respuesta = await cliente.GetAsync(Url(ruta), Ct);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement;
            return json.GetProperty("value").EnumerateArray().Select(x => x.GetProperty("Id").GetInt64()).OrderBy(i => i).ToArray();
        }

        private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        private static StringContent Ref(string ruta) => Json($"{{\"@odata.id\":\"http://localhost{Url(ruta)}\"}}");

        #region Lectura

        [Fact]
        public async Task Listas_CadaUsuarioVeLoSuyo_ElAdministradorTodo()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal([e.AutoAna], await IdsAsync(e.Ana, "Automoviles"));
            Assert.Equal([e.AutoBeto], await IdsAsync(e.Beto, "Automoviles"));
            Assert.Equal([e.ServiceAna], await IdsAsync(e.Ana, "ServiciosReparadores"));
            Assert.Equal([e.MantAna], await IdsAsync(e.Ana, "Mantenimientos"));
            Assert.Equal([e.AutoAna, e.AutoBeto], await IdsAsync(e.Admin, "Automoviles"));
            Assert.Equal([e.MantAna, e.MantBeto], await IdsAsync(e.Admin, "Mantenimientos"));
        }

        [Fact]
        public async Task PorClave_LoAjenoNoExiste()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal(HttpStatusCode.OK, (await e.Ana.GetAsync(Url($"Automoviles({e.AutoAna})"), Ct)).StatusCode);
            //Un SingleResult vacio responde 404.
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.GetAsync(Url($"Automoviles({e.AutoBeto})"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.GetAsync(Url($"Mantenimientos({e.MantBeto})/Accion"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await e.Admin.GetAsync(Url($"Automoviles({e.AutoBeto})"), Ct)).StatusCode);
        }

        [Fact]
        public async Task DesdeEntidadesCompartidas_NoSeVenDatosAjenos()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Navegacion (lazy loading) y $expand desde el taller, que es compartido.
            Assert.Equal([e.ServiceAna], await IdsAsync(e.Ana, $"EntidadesReparadoras({e.Taller})/ServiciosReparadores"));
            var expand = JsonDocument.Parse(await e.Ana.GetStringAsync(Url($"EntidadesReparadoras?$expand=ServiciosReparadores"), Ct)).RootElement;
            var services = expand.GetProperty("value")[0].GetProperty("ServiciosReparadores").EnumerateArray().Select(s => s.GetProperty("Id").GetInt64());
            Assert.Equal([e.ServiceAna], services);
        }

        [Fact]
        public async Task Usuarios_CadaUnoSeVeSoloASiMismo()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal([e.UsuarioAna], await IdsAsync(e.Ana, "Usuarios"));
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.GetAsync(Url($"Usuarios({e.UsuarioBeto})"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.GetAsync(Url($"Usuarios({e.UsuarioBeto})/Vehiculos"), Ct)).StatusCode);
            Assert.Equal([e.UsuarioAna, e.UsuarioBeto], await IdsAsync(e.Admin, "Usuarios"));
        }

        [Fact]
        public async Task NavegacionATipoAbstracto_AceptaOpcionesDeConsulta()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Usuario.Vehiculos es una coleccion de Vehiculo (abstracto): OData valida $top/$count con ese tipo.
            //Sin opciones de consulta en el tipo abstracto, $top=10 respondia 400 ("The limit of '0' for Top query").
            foreach (var (cliente, usuarioId, auto) in new[] { (e.Ana, e.UsuarioAna, e.AutoAna), (e.Admin, e.UsuarioBeto, e.AutoBeto) })
            {
                var ruta = $"Usuarios({usuarioId})/Vehiculos?$top=10&$skip=0&$count=true&$orderby=Id&$filter=Id gt 0";
                var respuesta = await cliente.GetAsync(Url(ruta), Ct);
                Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
                var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct)).RootElement;
                Assert.Equal(1, json.GetProperty("@odata.count").GetInt64());
                Assert.Equal(auto, json.GetProperty("value")[0].GetProperty("Id").GetInt64());
            }
        }

        [Fact]
        public async Task Telefonos_LosPropiosYLosDeReparadores()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal(new[] { e.TelAna, e.TelReparador }.OrderBy(i => i), await IdsAsync(e.Ana, "Telefonos"));
        }

        #endregion

        #region Escritura

        [Fact]
        public async Task ModificarYBorrarLoAjeno_404()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.PatchAsync(Url($"Automoviles({e.AutoBeto})"), Json("{\"Kilometraje\":5}"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.DeleteAsync(Url($"Mantenimientos({e.MantBeto})"), Ct)).StatusCode);
            Assert.True((await e.Ana.PatchAsync(Url($"Automoviles({e.AutoAna})"), Json("{\"Kilometraje\":5}"), Ct)).IsSuccessStatusCode);
            Assert.Equal(2, await e.Host.EnDominioAsync(ctx => ctx.Mantenimientos.CountAsync(Ct)));
        }

        [Fact]
        public async Task TelefonoDeReparador_VisibleNoModificable()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal(HttpStatusCode.OK, (await e.Ana.GetAsync(Url($"Telefonos({e.TelReparador})"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.PatchAsync(Url($"Telefonos({e.TelReparador})"), Json("{\"Numero\":\"999\"}"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.DeleteAsync(Url($"Telefonos({e.TelReparador})"), Ct)).StatusCode);
            Assert.True((await e.Ana.PatchAsync(Url($"Telefonos({e.TelAna})"), Json("{\"Numero\":\"999\"}"), Ct)).IsSuccessStatusCode);
        }

        [Fact]
        public async Task Ref_HaciaEntidadesAjenas_Rechazado()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Mi service al auto de Beto; mi auto a nombre de Beto; tomar el telefono del reparador.
            Assert.False((await e.Ana.PutAsync(Url($"ServiciosReparadores({e.ServiceAna})/Vehiculo/$ref"), Ref($"Automoviles({e.AutoBeto})"), Ct)).IsSuccessStatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.PutAsync(Url($"Automoviles({e.AutoAna})/Usuario/$ref"), Ref($"Usuarios({e.UsuarioBeto})"), Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await e.Ana.PostAsync(Url($"Usuarios({e.UsuarioAna})/Telefonos/$ref"), Ref($"Telefonos({e.TelReparador})"), Ct)).StatusCode);

            var vehiculoDelService = await e.Host.EnDominioAsync(async ctx =>
                (await ctx.ServiciosReparadores.Include(s => s.Vehiculo).SingleAsync(s => s.Id == e.ServiceAna, Ct)).Vehiculo.Id);
            Assert.Equal(e.AutoAna, vehiculoDelService);
        }

        [Fact]
        public async Task AltaDeAutomovil_QuedaANombreDeQuienLaCrea()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Ana.PostAsync(Url("Automoviles"), Json("{\"Patente\":\"AB123CD\",\"NumeroChasis\":\"X1\",\"AnioFabricacion\":2021,\"Kilometraje\":0}"), Ct);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            Assert.Equal(2, (await IdsAsync(e.Ana, "Automoviles")).Length);
            var dueno = await e.Host.EnDominioAsync(async ctx =>
                (await ctx.Automoviles.Include(a => a.Usuario).SingleAsync(a => a.Patente == "AB123CD", Ct)).Usuario.Id);
            Assert.Equal(e.UsuarioAna, dueno);
        }

        [Fact]
        public async Task AltaDeAutomovil_CuentaSinVinculo_400()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;
            var sinVinculo = await e.Host.ClienteConAsync(Roles.Usuario);

            var respuesta = await sinVinculo.PostAsync(Url("Automoviles"), Json("{\"Patente\":\"AB123CE\",\"NumeroChasis\":\"X\",\"AnioFabricacion\":2021}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }

        [Fact]
        public async Task AltaDesdeElPadre_CreaElHijoVinculado()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;
            const string service = "{\"FechaInicio\":\"2026-01-01T00:00:00Z\",\"FechaFin\":\"2026-01-02T00:00:00Z\",\"KilometrajeVehiculo\":1500,\"MontoManoObra\":0}";

            var propio = await e.Ana.PostAsync(Url($"Automoviles({e.AutoAna})/ServiciosReparadores"), Json(service), Ct);
            var ajeno = await e.Ana.PostAsync(Url($"Automoviles({e.AutoBeto})/ServiciosReparadores"), Json(service), Ct);
            var suelto = await e.Ana.PostAsync(Url("ServiciosReparadores"), Json(service), Ct);

            Assert.Equal(HttpStatusCode.Created, propio.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, ajeno.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, suelto.StatusCode);
            Assert.Equal(2, (await IdsAsync(e.Ana, $"Automoviles({e.AutoAna})/ServiciosReparadores")).Length);
            Assert.Single(await IdsAsync(e.Beto, "ServiciosReparadores"));
        }

        [Fact]
        public async Task AltaDesdeElPadre_MantenimientosYTelefonos()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var mant = await e.Ana.PostAsync(Url($"ServiciosReparadores({e.ServiceAna})/Mantenimientos"), Json("{\"Accion\":\"Reemplazo\",\"MontoRecambio\":10}"), Ct);
            var tel = await e.Ana.PostAsync(Url($"Usuarios({e.UsuarioAna})/Telefonos"), Json("{\"Numero\":\"12345\"}"), Ct);
            var telAjeno = await e.Ana.PostAsync(Url($"Usuarios({e.UsuarioBeto})/Telefonos"), Json("{\"Numero\":\"12345\"}"), Ct);

            Assert.Equal(HttpStatusCode.Created, mant.StatusCode);
            Assert.Equal(HttpStatusCode.Created, tel.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, telAjeno.StatusCode);
            Assert.Equal(2, (await IdsAsync(e.Ana, "Mantenimientos")).Length);
            Assert.Equal(3, (await IdsAsync(e.Ana, "Telefonos")).Length);
        }

        [Fact]
        public async Task AltaDesdeElPadre_ValidaElHijo()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var invalido = await e.Ana.PostAsync(Url($"Usuarios({e.UsuarioAna})/Telefonos"), Json("{\"Numero\":\"44-ABC\"}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, invalido.StatusCode);
        }

        #endregion
    }
}
