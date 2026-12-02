using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Controllers;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    public class SeguridadTests
    {
        private static string Url(string entitySet) => $"/{UriConstants.PrefijoRutaOData}/{entitySet}";

        private static StringContent JsonVacio() => new("{}", Encoding.UTF8, "application/json");

        #region Autenticacion (HTTP)

        [Fact]
        public async Task RutasOData_SinToken_Responden401()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = host.GetTestClient();
            var ct = TestContext.Current.CancellationToken;

            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync(Url(EntitySet.Pais), ct)).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync($"/{UriConstants.PrefijoRutaOData}/$metadata", ct)).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.PostAsync(Url(EntitySet.Pais), JsonVacio(), ct)).StatusCode);
        }

        [Fact]
        public async Task RutasAnonimas_RespondenSinToken()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = host.GetTestClient();
            var ct = TestContext.Current.CancellationToken;

            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/version", ct)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/{UriConstants.ContratoOpenApiJson}", ct)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync($"/{UriConstants.ContratoOpenApiYaml}", ct)).StatusCode);
        }

        [Fact]
        public async Task Token_FirmadoConOtraClave_EsRechazado()
        {
            using var host = await HostDePrueba.CrearAsync();
            var otro = new GeneradorToken(Options.Create(new OpcionesJwt { Clave = new string('x', 40) }), TimeProvider.System);
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                otro.Generar(new Cuenta { Id = 1, UserName = "intruso" }, [Roles.Administrador]).Token);

            var respuesta = await cliente.GetAsync("/auth/me", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }

        [Fact]
        public async Task Usuario_NoPuedeEscribirCatalogos_403()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = host.ClienteCon(Roles.Usuario);
            var ct = TestContext.Current.CancellationToken;

            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.PostAsync(Url(EntitySet.Pais), JsonVacio(), ct)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.PatchAsync($"{Url(EntitySet.Moneda)}('ARS')", JsonVacio(), ct)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.DeleteAsync($"{Url(EntitySet.Marca)}(1)", ct)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.PostAsync($"{Url(EntitySet.Marca)}(1)/Categorias/$ref", JsonVacio(), ct)).StatusCode);
        }

        [Fact]
        public async Task CuentaSinRol_NoPuedeEscribirNada_403()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = host.ClienteCon();

            var respuesta = await cliente.PostAsync(Url(EntitySet.Automovil), JsonVacio(), TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        }

        #endregion

        #region Matriz de acceso y filtro

        private static readonly string[] UsoDiario =
            [EntitySet.Automovil, EntitySet.ServicioReparador, EntitySet.Mantenimiento, EntitySet.Telefono, EntitySet.Usuario];

        public static TheoryData<string> ControllersOData() => new(
            typeof(Startup).Assembly.GetTypes()
                .Where(t => !t.IsAbstract && t.BaseType is { IsGenericType: true } b && b.GetGenericTypeDefinition() == typeof(GenericController<,>))
                .Select(t => t.Name[..^"Controller".Length])
                .OrderBy(n => n));

        [Theory]
        [MemberData(nameof(ControllersOData))]
        public void Politica_EscrituraSegunElEntitySet(string entitySet)
        {
            var roles = new PoliticaAccesoEntidades().RolesConEscritura(entitySet);

            var esperado = UsoDiario.Contains(entitySet) ? new[] { Roles.Administrador, Roles.Usuario } : [Roles.Administrador];
            Assert.Equal(esperado, roles);
        }

        [Fact]
        public void Politica_EntitySetDesconocido_SoloAdministrador()
        {
            Assert.Equal([Roles.Administrador], new PoliticaAccesoEntidades().RolesConEscritura("NoExiste"));
        }

        private static AuthorizationFilterContext Contexto(Type controller, string metodo, params string[] roles)
        {
            var claims = roles.Select(r => new Claim(ConfiguracionSeguridad.ClaimRol, r)).Append(new Claim(JwtRegisteredClaimNames.Sub, "1"));
            var http = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Prueba", JwtRegisteredClaimNames.Name, ConfiguracionSeguridad.ClaimRol))
            };
            http.Request.Method = metodo;
            var accion = new ControllerActionDescriptor
            {
                ControllerName = controller.Name[..^"Controller".Length],
                ControllerTypeInfo = controller.GetTypeInfo()
            };

            return new AuthorizationFilterContext(new ActionContext(http, new RouteData(), accion), new List<IFilterMetadata>());
        }

        [Theory]
        [InlineData(typeof(PaisesController), "POST", Roles.Administrador, true)]
        [InlineData(typeof(PaisesController), "POST", Roles.Usuario, false)]
        [InlineData(typeof(PaisesController), "GET", Roles.Usuario, true)]
        [InlineData(typeof(AutomovilesController), "POST", Roles.Usuario, true)]
        [InlineData(typeof(AutomovilesController), "PATCH", Roles.Usuario, true)]
        [InlineData(typeof(MantenimientosController), "DELETE", Roles.Usuario, true)]
        [InlineData(typeof(EntidadesReparadorasController), "PUT", Roles.Usuario, false)]
        [InlineData(typeof(ReparadoresController), "POST", Roles.Usuario, false)]
        [InlineData(typeof(DireccionesController), "PATCH", Roles.Usuario, false)]
        [InlineData(typeof(MonedasController), "DELETE", Roles.Administrador, true)]
        public async Task Filtro_AplicaLaMatrizDeAcceso(Type controller, string metodo, string rol, bool permitido)
        {
            var contexto = Contexto(controller, metodo, rol);

            await new FiltroAccesoEntidades(new PoliticaAccesoEntidades()).OnAuthorizationAsync(contexto);

            if (permitido)
            {
                Assert.Null(contexto.Result);
            }
            else
            {
                Assert.IsType<ForbidResult>(contexto.Result);
            }
        }

        [Fact]
        public async Task Filtro_NoAfectaControllersFueraDeOData()
        {
            var contexto = Contexto(typeof(CuentasController), "POST", Roles.Usuario);

            await new FiltroAccesoEntidades(new PoliticaAccesoEntidades()).OnAuthorizationAsync(contexto);

            Assert.Null(contexto.Result);
        }

        #endregion

        #region Token

        private class RelojFijo(DateTimeOffset ahora) : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => ahora;
        }

        [Fact]
        public void GeneradorToken_IncluyeClaimsYVencimiento()
        {
            var ahora = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
            var opciones = new OpcionesJwt { Clave = HostDePrueba.ClaveJwt, MinutosExpiracion = 60 };
            var generador = new GeneradorToken(Options.Create(opciones), new RelojFijo(ahora));
            var cuenta = new Cuenta { Id = 7, UserName = "ana", Email = "ana@ejemplo.com", UsuarioId = 42 };

            var emitido = generador.Generar(cuenta, [Roles.Usuario]);

            Assert.Equal(ahora.AddMinutes(60), emitido.ExpiraEn);
            var token = new JsonWebToken(emitido.Token);
            Assert.Equal("7", token.Subject);
            Assert.Equal("ana", token.GetClaim(JwtRegisteredClaimNames.Name).Value);
            Assert.Equal("ana@ejemplo.com", token.GetClaim(JwtRegisteredClaimNames.Email).Value);
            Assert.Equal("42", token.GetClaim(GeneradorToken.ClaimUsuarioId).Value);
            Assert.Equal([Roles.Usuario], token.Claims.Where(c => c.Type == ConfiguracionSeguridad.ClaimRol).Select(c => c.Value));
            Assert.Equal("SiMaVeh", token.Issuer);
            Assert.Equal(ahora.AddMinutes(60).UtcDateTime, token.ValidTo);
        }

        [Fact]
        public void GeneradorToken_SinUsuarioVinculado_NoIncluyeElClaim()
        {
            var generador = new GeneradorToken(Options.Create(new OpcionesJwt { Clave = HostDePrueba.ClaveJwt }), TimeProvider.System);

            var token = new JsonWebToken(generador.Generar(new Cuenta { Id = 1, UserName = "admin" }, [Roles.Administrador]).Token);

            Assert.False(token.TryGetClaim(GeneradorToken.ClaimUsuarioId, out _));
        }

        #endregion
    }
}
