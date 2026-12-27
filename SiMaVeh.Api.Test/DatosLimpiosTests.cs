using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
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
    /// Datos limpios (decisiones del 2026-12-26): los textos se recortan al recibirlos, los codigos se pasan a
    /// mayusculas, los formatos se validan y los datos unicos no se repiten (<see cref="VerificadorUnicidad"/>).
    /// </summary>
    public class DatosLimpiosTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        private static StringContent Ref(string ruta) => Json($"{{\"@odata.id\":\"http://localhost{Url(ruta)}\"}}");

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

        #region Recorte y mayusculas

        [Fact]
        public async Task Post_TextoConEspacios_SeGuardaRecortado()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var respuesta = await admin.PostAsync(Url("Marcas"), Json("{\"Nombre\":\"  Marca Recortada \\t\"}"), Ct);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            Assert.True(await host.EnDominioAsync(ctx => ctx.Marcas.AnyAsync(m => m.Nombre == "Marca Recortada", Ct)));
        }

        [Fact]
        public async Task PostYPatch_TextoConSoloEspacios_EsObligatorio()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var marca = await CrearAsync(host, ctx => ctx.Add(new Marca { Nombre = "Marca" }).Entity);
            var esperados = new ValidadorMarca().Validate(new Marca { Nombre = string.Empty }).Errors.Select(e => e.ErrorMessage);

            var alta = await admin.PostAsync(Url("Marcas"), Json("{\"Nombre\":\"   \"}"), Ct);
            var edicion = await PatchAsync(admin, $"Marcas({marca.Id})", "{\"Nombre\":\"   \"}");

            Assert.Equal(HttpStatusCode.BadRequest, alta.StatusCode);
            Assert.Equal(esperados, await MensajesAsync(alta));
            Assert.Equal(HttpStatusCode.BadRequest, edicion.StatusCode);
            Assert.Equal(esperados, await MensajesAsync(edicion));
            Assert.Equal("Marca", await host.EnDominioAsync(ctx => ctx.Marcas.Where(m => m.Id == marca.Id).Select(m => m.Nombre).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Codigos_SeGuardanEnMayusculas()
        {
            using var host = await HostDePrueba.CrearAsync();
            var usuarioId = await host.CrearUsuarioAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            using var usuario = await host.ClienteConAsync(usuarioId, Roles.Usuario);

            var moneda = await admin.PostAsync(Url("Monedas"), Json("{\"Id\":\" qqq \",\"Nombre\":\"Moneda de prueba\"}"), Ct);
            var localidad = await admin.PostAsync(Url("Localidades"), Json("{\"Nombre\":\"Bernal\",\"CPA\":\"b1876abc\"}"), Ct);
            var auto = await usuario.PostAsync(Url("Automoviles"), Json("{\"Patente\":\" ab123cd \",\"NumeroChasis\":\"CH-1\",\"AnioFabricacion\":2020,\"Kilometraje\":0}"), Ct);

            Assert.Equal(HttpStatusCode.Created, moneda.StatusCode);
            Assert.Equal(HttpStatusCode.Created, localidad.StatusCode);
            Assert.Equal(HttpStatusCode.Created, auto.StatusCode);
            Assert.True(await host.EnDominioAsync(ctx => ctx.Monedas.AnyAsync(m => m.Id == "QQQ", Ct)));
            Assert.True(await host.EnDominioAsync(ctx => ctx.Localidades.AnyAsync(l => l.CPA == "B1876ABC", Ct)));
            Assert.True(await host.EnDominioAsync(ctx => ctx.Automoviles.IgnoreQueryFilters().AnyAsync(a => a.Patente == "AB123CD", Ct)));
        }

        #endregion

        #region Formatos

        [Theory]
        [InlineData("Monedas", "{\"Id\":\"AR\",\"Nombre\":\"Moneda\"}", ValidadorMoneda.MensajeCodigo)]
        [InlineData("Localidades", "{\"Nombre\":\"Bernal\",\"CPA\":\"187\"}", ValidadorLocalidad.MensajeCPA)]
        public async Task Post_ConFormatoInvalido_Responde400ConElMensajeDelFormato(string conjunto, string cuerpo, string mensaje)
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);

            var respuesta = await admin.PostAsync(Url(conjunto), Json(cuerpo), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([mensaje], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task Post_AutomovilConPatenteInvalida_Responde400()
        {
            using var host = await HostDePrueba.CrearAsync();
            var usuarioId = await host.CrearUsuarioAsync();
            using var usuario = await host.ClienteConAsync(usuarioId, Roles.Usuario);

            var respuesta = await usuario.PostAsync(Url("Automoviles"), Json("{\"Patente\":\"AB 12\",\"NumeroChasis\":\"CH-1\",\"AnioFabricacion\":2020}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([ValidadorAutomovil.MensajePatente], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task Patch_DniConPuntos_Responde400()
        {
            //El formato del DNI depende del tipo de documento: se controla al editar una persona que ya lo tiene.
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var usuario = await CrearAsync(host, ctx =>
            {
                var dni = ctx.Add(new TipoDocumento { Nombre = "DNI" }).Entity;
                return ctx.Add(new Usuario { Nombre = "Ana", Apellido = "Gomez", NumeroDocumento = "30111222" }.Cambiar(dni)).Entity;
            });

            var invalido = await PatchAsync(admin, $"Usuarios({usuario.Id})", "{\"NumeroDocumento\":\"30.111.222\"}");
            var valido = await PatchAsync(admin, $"Usuarios({usuario.Id})", "{\"NumeroDocumento\":\"3011122\"}");

            Assert.Equal(HttpStatusCode.BadRequest, invalido.StatusCode);
            Assert.Equal([ValidadorPersona.MensajeDni], await MensajesAsync(invalido));
            Assert.Equal(HttpStatusCode.NoContent, valido.StatusCode);
        }

        [Fact]
        public async Task Post_TelefonoConPrefijoYSeparadores_SeGuarda()
        {
            using var host = await HostDePrueba.CrearAsync();
            var usuarioId = await host.CrearUsuarioAsync();
            using var usuario = await host.ClienteConAsync(usuarioId, Roles.Usuario);

            var respuesta = await usuario.PostAsync(Url($"Usuarios({usuarioId})/Telefonos"), Json("{\"Numero\":\"+54 11 4444-5555\"}"), Ct);

            Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
            Assert.True(await host.EnDominioAsync(ctx => ctx.Telefonos.AnyAsync(t => t.Numero == "+54 11 4444-5555", Ct)));
        }

        #endregion

        #region Duplicados

        [Fact]
        public async Task Post_NombreRepetidoSinDistinguirMayusculas_Responde400YNoCrea()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            await CrearAsync(host, ctx => ctx.Add(new Marca { Nombre = "Marca Unica" }).Entity);

            var respuesta = await admin.PostAsync(Url("Marcas"), Json("{\"Nombre\":\" marca UNICA \"}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(["Ya existe una marca con el nombre 'marca UNICA'."], await MensajesAsync(respuesta));
            Assert.Equal(1, await host.EnDominioAsync(ctx => ctx.Marcas.CountAsync(m => m.Nombre.ToLower() == "marca unica", Ct)));
        }

        [Fact]
        public async Task Patch_NombreDeOtra_Responde400_ElPropioNo()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (primera, segunda) = await host.EnDominioAsync(async ctx =>
            {
                var a = ctx.Add(new CategoriaMarca { Nombre = "Categoria A" }).Entity;
                var b = ctx.Add(new CategoriaMarca { Nombre = "Categoria B" }).Entity;
                await ctx.SaveChangesAsync(Ct);
                return (a.Id, b.Id);
            });

            var repetido = await PatchAsync(admin, $"CategoriasMarca({segunda})", "{\"Nombre\":\"categoria a\"}");
            var propio = await PatchAsync(admin, $"CategoriasMarca({primera})", "{\"Nombre\":\"CATEGORIA A\"}");

            Assert.Equal(HttpStatusCode.BadRequest, repetido.StatusCode);
            Assert.Equal(["Ya existe una categoría de marca con el nombre 'categoria a'."], await MensajesAsync(repetido));
            Assert.Equal(HttpStatusCode.NoContent, propio.StatusCode);
        }

        [Fact]
        public async Task Put_ConValorRepetido_Responde400()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var segundo = await host.EnDominioAsync(async ctx =>
            {
                ctx.Add(new Pais { Nombre = "Pais A" });
                var b = ctx.Add(new Pais { Nombre = "Pais B" }).Entity;
                await ctx.SaveChangesAsync(Ct);
                return b.Id;
            });

            var respuesta = await admin.PutAsync(Url($"Paises({segundo})"), Json($"{{\"Id\":{segundo},\"Nombre\":\"Pais A\"}}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(["Ya existe un país con el nombre 'Pais A'."], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task NombreDentroDelPadre_SeRepiteEnOtroPadre_NoEnElMismo()
        {
            //Cambiar el padre por $ref tambien se controla: la provincia no puede repetir su nombre en el pais nuevo.
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (paisA, provinciaB) = await host.EnDominioAsync(async ctx =>
            {
                var a = ctx.Add(new Pais { Nombre = "Pais A" }).Entity;
                var b = ctx.Add(new Pais { Nombre = "Pais B" }).Entity;
                ctx.Add(new Provincia { Nombre = "Central" }.Cambiar(a));
                var enB = ctx.Add(new Provincia { Nombre = "Central" }.Cambiar(b)).Entity;
                await ctx.SaveChangesAsync(Ct);
                return (a.Id, enB.Id);
            });

            var respuesta = await admin.PutAsync(Url($"Provincias({provinciaB})/Pais/$ref"), Ref($"Paises({paisA})"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(["Ya existe una provincia con el nombre 'Central' en ese país."], await MensajesAsync(respuesta));
            Assert.NotEqual(paisA, await host.EnDominioAsync(ctx => ctx.Provincias.Where(p => p.Id == provinciaB).Select(p => p.Pais.Id).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Documento_SeRepiteSoloConElMismoTipo()
        {
            using var host = await HostDePrueba.CrearAsync();
            using var admin = await host.ClienteConAsync(Roles.Administrador);
            var (dni, sinTipo) = await host.EnDominioAsync(async ctx =>
            {
                var tipo = ctx.Add(new TipoDocumento { Nombre = "DNI" }).Entity;
                ctx.Add(new Usuario { Nombre = "Ana", Apellido = "Gomez", NumeroDocumento = "30111222" }.Cambiar(tipo));
                //Un reparador puede tener el mismo documento que un usuario: puede ser la misma persona.
                ctx.Add(new Reparador { Nombre = "Ana", Apellido = "Gomez", NumeroDocumento = "30111222" }.Cambiar(tipo));
                var otro = ctx.Add(new Usuario { Nombre = "Beto", Apellido = "Perez", NumeroDocumento = "30111222" }).Entity;
                await ctx.SaveChangesAsync(Ct);
                return (tipo.Id, otro.Id);
            });

            var respuesta = await admin.PutAsync(Url($"Usuarios({sinTipo})/TipoDocumento/$ref"), Ref($"TiposDocumento({dni})"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(["Ya existe un usuario con ese tipo de documento y el número '30111222'."], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task Patente_NoSeRepiteAunqueElAutoSeaDeOtroUsuario()
        {
            using var host = await HostDePrueba.CrearAsync();
            var ana = await host.CrearUsuarioAsync("Ana");
            var beto = await host.CrearUsuarioAsync("Beto");
            await CrearAsync(host, ctx => ctx.Add(new Automovil { Patente = "AB123CD", NumeroChasis = "CH-B", AnioFabricacion = 2020 }
                .Cambiar(ctx.Usuarios.Single(u => u.Id == beto))).Entity);
            using var cliente = await host.ClienteConAsync(ana, Roles.Usuario);

            var patente = await cliente.PostAsync(Url("Automoviles"), Json("{\"Patente\":\"ab123cd\",\"NumeroChasis\":\"CH-A\",\"AnioFabricacion\":2020}"), Ct);
            var chasis = await cliente.PostAsync(Url("Automoviles"), Json("{\"Patente\":\"AA111BB\",\"NumeroChasis\":\"ch-b\",\"AnioFabricacion\":2020}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, patente.StatusCode);
            Assert.Equal(["Ya existe un automóvil con la patente 'AB123CD'."], await MensajesAsync(patente));
            Assert.Equal(HttpStatusCode.BadRequest, chasis.StatusCode);
            Assert.Equal(["Ya existe un automóvil con el número de chasis 'ch-b'."], await MensajesAsync(chasis));
        }

        [Fact]
        public async Task DuplicadoQueYaEstaba_NoImpideEditarOtrosDatos()
        {
            //Sin indice unico, la base puede tener duplicados de antes: solo se controla lo que cambia.
            using var host = await HostDePrueba.CrearAsync();
            var ana = await host.CrearUsuarioAsync();
            var auto = await CrearAsync(host, ctx =>
            {
                var usuario = ctx.Usuarios.Single(u => u.Id == ana);
                ctx.Add(new Automovil { Patente = "AB123CD", NumeroChasis = "CH-1", AnioFabricacion = 2020 }.Cambiar(usuario));
                return ctx.Add(new Automovil { Patente = "AB123CD", NumeroChasis = "CH-2", AnioFabricacion = 2020 }.Cambiar(usuario)).Entity;
            });
            using var cliente = await host.ClienteConAsync(ana, Roles.Usuario);

            var respuesta = await PatchAsync(cliente, $"Automoviles({auto.Id})", "{\"Kilometraje\":5000}");

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        }

        #endregion
    }
}
