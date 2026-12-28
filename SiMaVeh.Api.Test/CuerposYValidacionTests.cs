using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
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
    /// Cuerpos de POST/PUT/PATCH y enlaces de $ref: los cuerpos no llevan entidades anidadas ni colecciones (las relaciones
    /// simples van como enlaces, ver <see cref="EnlacesCuerpoTests"/>), PATCH valida la entidad resultante y un enlace de
    /// $ref tiene que apuntar al tipo de la navegacion.
    /// </summary>
    public class CuerposYValidacionTests
    {
        private static CancellationToken Ct => TestContext.Current.CancellationToken;

        private const long IdMarca = 7;
        private const long IdPais = 8;
        private const long IdGrupo = 9;
        private const long IdModelo = 10;

        private sealed class Escenario
        {
            public IHost Host;
            public HttpClient Ana, Admin;
            public long UsuarioAna, AutoAna;
        }

        /// <summary>
        /// Ana (Usuario) con un automovil del modelo <see cref="IdModelo"/>; una Marca, un Pais y un GrupoModelo sin marca.
        /// El Pais tiene el mismo Id que una Marca inexistente y la Marca el de un Pais inexistente.
        /// </summary>
        private static async Task<Escenario> EscenarioAsync()
        {
            var e = new Escenario { Host = await HostDePrueba.CrearAsync() };
            e.UsuarioAna = await e.Host.CrearUsuarioAsync("Ana");
            e.AutoAna = await e.Host.EnDominioAsync(async ctx =>
            {
                var usuario = await ctx.Usuarios.SingleAsync(u => u.Id == e.UsuarioAna, Ct);
                var modelo = new ModeloVehiculo { Id = IdModelo, Version = "Original" };
                var auto = new Automovil { Patente = "AAA111", NumeroChasis = "CH1", AnioFabricacion = 2020 };
                auto.Cambiar(usuario);
                auto.Cambiar(modelo);
                ctx.AddRange(modelo, auto,
                    new Marca { Id = IdMarca, Nombre = "Marca" },
                    new Pais { Id = IdPais, Nombre = "Pais" },
                    new GrupoModelo { Id = IdGrupo, Nombre = "Grupo" });
                await ctx.SaveChangesAsync(Ct);
                return auto.Id;
            });

            e.Ana = await e.Host.ClienteConAsync(e.UsuarioAna, Roles.Usuario);
            e.Admin = await e.Host.ClienteConAsync(Roles.Administrador);
            return e;
        }

        private static string Url(string ruta) => $"/{UriConstants.PrefijoRutaOData}/{ruta}";

        private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

        private static StringContent Ref(string url) => Json($"{{\"@odata.id\":\"{url}\"}}");

        private static Task<HttpResponseMessage> PatchAsync(HttpClient cliente, string ruta, string json) =>
            cliente.PatchAsync(Url(ruta), Json(json), Ct);

        #region POST y PUT validan la entidad

        private static async Task<string[]> MensajesAsync(HttpResponseMessage respuesta)
        {
            using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(Ct));
            return [.. documento.RootElement.EnumerateArray().Select(m => m.GetString())];
        }

        private static string[] Mensajes<T>(AbstractValidator<T> validador, T entidad) =>
            [.. validador.Validate(entidad).Errors.Select(e => e.ErrorMessage)];

        [Fact]
        public async Task Post_Invalido_Responde400ConLosMensajesDelValidadorUnaVez()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Ana.PostAsync(Url("Automoviles"), Json("{\"Patente\":\"\",\"AnioFabricacion\":1800}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            var esperados = Mensajes(new ValidadorAutomovil(), new Automovil { Patente = string.Empty, AnioFabricacion = 1800 });
            Assert.True(esperados.Length > 1);
            Assert.Equal(esperados.Order(), (await MensajesAsync(respuesta)).Order());
            Assert.Equal(1, await e.Host.EnDominioAsync(ctx => ctx.Automoviles.CountAsync(Ct)));
        }

        [Fact]
        public async Task Put_Invalido_Responde400ConLosMensajesDelValidadorUnaVez()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Admin.PutAsync(Url($"Marcas({IdMarca})"), Json($"{{\"Id\":{IdMarca},\"Nombre\":\"\"}}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(Mensajes(new ValidadorMarca(), new Marca { Nombre = string.Empty }), await MensajesAsync(respuesta));
            Assert.Equal("Marca", await e.Host.EnDominioAsync(ctx => ctx.Marcas.Where(m => m.Id == IdMarca).Select(m => m.Nombre).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Post_DesdeElPadreInvalido_Responde400YNoCreaNada()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Solo espacios: se recorta y queda vacio.
            var respuesta = await e.Ana.PostAsync(Url($"Usuarios({e.UsuarioAna})/Telefonos"), Json("{\"Numero\":\"   \"}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(Mensajes(new ValidadorTelefono(), new Telefono { Numero = string.Empty }), await MensajesAsync(respuesta));
            Assert.Equal(0, await e.Host.EnDominioAsync(ctx => ctx.Telefonos.CountAsync(Ct)));
        }

        [Theory]
        [InlineData("{\"Nombre\":")]
        [InlineData("{\"NoExiste\":1}")]
        [InlineData("")]
        public async Task Post_MalFormado_Responde400SinLosMensajesDelValidador(string cuerpo)
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Admin.PostAsync(Url("Marcas"), Json(cuerpo), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Empty((await MensajesAsync(respuesta)).Intersect(Mensajes(new ValidadorMarca(), new Marca())));
            Assert.Equal(1, await e.Host.EnDominioAsync(ctx => ctx.Marcas.CountAsync(Ct)));
        }

        #endregion

        #region PATCH valida la entidad resultante

        [Fact]
        public async Task Patch_ConValorInvalido_Responde400YNoGuarda()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await PatchAsync(e.Ana, $"Automoviles({e.AutoAna})", "{\"Patente\":\"\"}");
            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Contains("Patente", await respuesta.Content.ReadAsStringAsync(Ct));
            Assert.Equal(HttpStatusCode.BadRequest, (await PatchAsync(e.Admin, $"Marcas({IdMarca})", "{\"Nombre\":null}")).StatusCode);

            Assert.Equal("AAA111", await e.Host.EnDominioAsync(ctx => ctx.Automoviles.Where(a => a.Id == e.AutoAna).Select(a => a.Patente).SingleAsync(Ct)));
            Assert.Equal("Marca", await e.Host.EnDominioAsync(ctx => ctx.Marcas.Where(m => m.Id == IdMarca).Select(m => m.Nombre).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Patch_Valido_SigueFuncionando()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            Assert.Equal(HttpStatusCode.NoContent, (await PatchAsync(e.Ana, $"Automoviles({e.AutoAna})", "{\"Patente\":\"BBB222\"}")).StatusCode);

            Assert.Equal("BBB222", await e.Host.EnDominioAsync(ctx => ctx.Automoviles.Where(a => a.Id == e.AutoAna).Select(a => a.Patente).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Patch_DeLaClave_Responde400()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await PatchAsync(e.Admin, $"Marcas({IdMarca})", "{\"Id\":999}");

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Contains(MensajesApi.ClaveNoModificable, await respuesta.Content.ReadAsStringAsync(Ct));

            Assert.True(await e.Host.EnDominioAsync(ctx => ctx.Marcas.AnyAsync(m => m.Id == IdMarca, Ct)));
        }

        #endregion

        #region Los cuerpos no llevan relaciones

        [Fact]
        public async Task Post_ConRelacionAnidada_Responde400YNoCreaNada()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Deep insert: un Usuario no puede crear un ModeloVehiculo (catalogo de Administrador) dentro de su automovil.
            var cuerpo = "{\"Patente\":\"AB123CD\",\"NumeroChasis\":\"X1\",\"AnioFabricacion\":2021,\"ModeloVehiculo\":{\"Version\":\"Colado\"}}";
            var respuesta = await e.Ana.PostAsync(Url("Automoviles"), Json(cuerpo), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Contains(string.Format(MensajesApi.RelacionEnCuerpo, nameof(Automovil.ModeloVehiculo)), await respuesta.Content.ReadAsStringAsync(Ct));
            Assert.Equal(1, await e.Host.EnDominioAsync(ctx => ctx.Automoviles.CountAsync(Ct)));
            Assert.Equal(1, await e.Host.EnDominioAsync(ctx => ctx.ModelosVehiculo.CountAsync(Ct)));
        }

        [Fact]
        public async Task Post_ConColeccionAnidada_Responde400()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Admin.PostAsync(Url("Paises"), Json("{\"Nombre\":\"Otro\",\"Provincias\":[{\"Nombre\":\"P\"}]}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(0, await e.Host.EnDominioAsync(ctx => ctx.Provincias.CountAsync(Ct)));
        }

        [Fact]
        public async Task Post_ConEnlacesAUnaColeccion_Responde400()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Los elementos de una coleccion se agregan con $ref: en el cuerpo solo van los enlaces de las relaciones simples.
            var cuerpo = $"{{\"Nombre\":\"Otra\",\"Categorias@odata.bind\":[\"http://localhost{Url("CategoriasMarca(1)")}\"]}}";
            var respuesta = await e.Admin.PostAsync(Url("Marcas"), Json(cuerpo), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Contains(string.Format(MensajesApi.ColeccionEnCuerpo, nameof(Marca.Categorias)), await respuesta.Content.ReadAsStringAsync(Ct));
            Assert.Equal(1, await e.Host.EnDominioAsync(ctx => ctx.Marcas.CountAsync(Ct)));
        }

        [Fact]
        public async Task Patch_ConRelacionAnidada_Responde400YNoModificaLaRelacionada()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await PatchAsync(e.Ana, $"Automoviles({e.AutoAna})", "{\"ModeloVehiculo\":{\"Version\":\"Modificado\"}}");

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal("Original", await e.Host.EnDominioAsync(ctx => ctx.ModelosVehiculo.Where(m => m.Id == IdModelo).Select(m => m.Version).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Put_ConRelacionAnidada_Responde400()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Admin.PutAsync(Url($"GruposModelo({IdGrupo})"),
                Json($"{{\"Id\":{IdGrupo},\"Nombre\":\"Grupo\",\"Marca\":{{\"Nombre\":\"Nueva\"}}}}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal(1, await e.Host.EnDominioAsync(ctx => ctx.Marcas.CountAsync(Ct)));
        }

        #endregion

        #region Enlaces de $ref

        [Fact]
        public async Task Ref_ConEnlaceAOtroEntitySet_Responde400YNoCambiaLaRelacion()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //El Pais tiene el Id de una Marca inexistente, y viceversa: se prueban los dos sentidos.
            var aPais = await e.Admin.PutAsync(Url($"GruposModelo({IdGrupo})/Marca/$ref"), Ref($"http://localhost{Url($"Paises({IdMarca})")}"), Ct);
            Assert.Equal(HttpStatusCode.BadRequest, aPais.StatusCode);
            Assert.Equal([MensajesApi.EnlaceInvalido], await MensajesAsync(aPais));

            await e.Host.EnDominioAsync(async ctx =>
            {
                ctx.Add(new Pais { Id = IdMarca, Nombre = "Pais con el Id de la marca" });
                await ctx.SaveChangesAsync(Ct);
                return true;
            });
            var otraVez = await e.Admin.PutAsync(Url($"GruposModelo({IdGrupo})/Marca/$ref"), Ref($"http://localhost{Url($"Paises({IdMarca})")}"), Ct);
            Assert.Equal(HttpStatusCode.BadRequest, otraVez.StatusCode);

            Assert.Null(await e.Host.EnDominioAsync(ctx => ctx.GruposModelo.Where(g => g.Id == IdGrupo).Select(g => g.Marca).SingleAsync(Ct)));
        }

        [Theory]
        [InlineData("/simaveh/Marcas")]
        [InlineData("/otro/prefijo")]
        [InlineData("/simaveh/NoExiste(1)")]
        public async Task Ref_ConEnlaceInvalido_Responde400(string ruta)
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Admin.PutAsync(Url($"GruposModelo({IdGrupo})/Marca/$ref"), Ref($"http://localhost{ruta}"), Ct);

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal([MensajesApi.EnlaceInvalido], await MensajesAsync(respuesta));
        }

        [Fact]
        public async Task Ref_ConEnlaceValido_SigueFuncionando()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            var respuesta = await e.Admin.PutAsync(Url($"GruposModelo({IdGrupo})/Marca/$ref"), Ref($"http://localhost{Url($"Marcas({IdMarca})")}"), Ct);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
            Assert.Equal(IdMarca, await e.Host.EnDominioAsync(ctx => ctx.GruposModelo.Where(g => g.Id == IdGrupo).Select(g => g.Marca.Id).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Ref_CategoriaDesdeLaMarca_LaAgrega()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;
            var categoria = await e.Host.EnDominioAsync(async ctx =>
            {
                var nueva = new CategoriaMarca { Nombre = "Categoria" };
                ctx.Add(nueva);
                await ctx.SaveChangesAsync(Ct);
                return nueva.Id;
            });

            //La navegacion es Categorias; su entity set, CategoriasMarca (antes se comparaba con este y respondia 501).
            var respuesta = await e.Admin.PostAsync(Url($"Marcas({IdMarca})/Categorias/$ref"), Ref($"http://localhost{Url($"CategoriasMarca({categoria})")}"), Ct);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
            Assert.True(await e.Host.EnDominioAsync(ctx => ctx.Marcas.Where(m => m.Id == IdMarca).AnyAsync(m => m.Categorias.Any(c => c.Id == categoria), Ct)));
        }

        [Fact]
        public async Task Ref_VehiculoDelServicio_LoAsigna()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;
            var servicio = await e.Host.EnDominioAsync(async ctx =>
            {
                var nuevo = new ServicioReparador { FechaInicio = DateTime.Today, FechaFin = DateTime.Today, KilometrajeVehiculo = 1000 };
                ctx.Add(nuevo);
                await ctx.SaveChangesAsync(Ct);
                return nuevo.Id;
            });

            //La navegacion es Vehiculo (el tipo), no Vehiculos (antes se comparaba con la coleccion y respondia 501).
            var respuesta = await e.Admin.PutAsync(Url($"ServiciosReparadores({servicio})/Vehiculo/$ref"), Ref($"http://localhost{Url($"Automoviles({e.AutoAna})")}"), Ct);

            Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
            Assert.Equal(e.AutoAna, await e.Host.EnDominioAsync(ctx => ctx.ServiciosReparadores.Where(s => s.Id == servicio).Select(s => s.Vehiculo.Id).SingleAsync(Ct)));
        }

        [Fact]
        public async Task Ref_UsuarioConEnlaceInvalido_NoDa500()
        {
            var e = await EscenarioAsync();
            using var _ = e.Host;

            //Los enlaces los lee tambien el filtro de propiedad, antes de la accion.
            var aPersona = await e.Ana.PutAsync(Url($"Automoviles({e.AutoAna})/Usuario/$ref"), Ref($"http://localhost{Url("Usuarios")}"), Ct);
            var aTelefono = await e.Ana.PostAsync(Url($"Usuarios({e.UsuarioAna})/Telefonos/$ref"), Ref($"http://localhost{Url("Telefonos")}"), Ct);

            Assert.Equal(HttpStatusCode.NotFound, aPersona.StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, aTelefono.StatusCode);
        }

        #endregion
    }
}
