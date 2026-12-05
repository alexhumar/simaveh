using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OData.Extensions;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.OData.UriParser;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Controllers;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Seguridad;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain.BusinessLogic.Entities;
using SiMaVeh.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    public class SeguridadTests
    {
        private static string Url(string entitySet) => $"/{UriConstants.PrefijoRutaOData}/{entitySet}";

        private static StringContent JsonVacio() => new("{}", Encoding.UTF8, "application/json");

        private static GeneradorToken Generador(OpcionesJwt opciones, TimeProvider reloj = null) =>
            new(Options.Create(opciones), new ProveedorClaveFirma(Options.Create(opciones)), reloj ?? TimeProvider.System);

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
            var otro = Generador(new OpcionesJwt { Clave = new string('x', 40) });
            var cliente = host.GetTestClient();
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                otro.Generar(new Cuenta { Id = 1, UserName = "intruso", SecurityStamp = "x" }, [Roles.Administrador]).Token);

            var respuesta = await cliente.GetAsync("/auth/me", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }

        [Fact]
        public async Task Token_DeCuentaInexistente_EsRechazado()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = host.GetTestClient();
            //Firma valida, pero la cuenta 999 no existe: el security stamp no coincide con nada.
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                Generador(new OpcionesJwt { Clave = HostDePrueba.ClaveJwt }).Generar(new Cuenta { Id = 999, UserName = "fantasma", SecurityStamp = "x" }, [Roles.Administrador]).Token);

            var respuesta = await cliente.GetAsync(Url(EntitySet.Pais), TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        }

        [Fact]
        public async Task Usuario_NoPuedeEscribirCatalogos_403()
        {
            using var host = await HostDePrueba.CrearAsync();
            var cliente = await host.ClienteConAsync(Roles.Usuario);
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
            var cliente = await host.ClienteConAsync();

            var respuesta = await cliente.PostAsync(Url(EntitySet.Automovil), JsonVacio(), TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        }

        #endregion

        #region Opciones JWT (validacion al iniciar)

        [Fact]
        public async Task SinClave_FueraDeDevelopment_LaApiNoArranca()
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string> { [$"{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}"] = null }, Environments.Production));

            Assert.Contains(error.Failures, f => f.Contains("Falta la clave de firma"));
        }

        [Fact]
        public async Task ClaveCorta_LaApiNoArranca()
        {
            var error = await Assert.ThrowsAsync<OptionsValidationException>(() =>
                HostDePrueba.CrearAsync(new Dictionary<string, string> { [$"{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}"] = "corta" }));

            Assert.Contains(error.Failures, f => f.Contains($"al menos {OpcionesJwt.LargoMinimoClave} caracteres"));
        }

        [Fact]
        public async Task SinClave_EnDevelopment_UsaUnaClaveEfimera()
        {
            using var host = await HostDePrueba.CrearAsync(
                new Dictionary<string, string> { [$"{OpcionesJwt.Seccion}:{nameof(OpcionesJwt.Clave)}"] = null }, Environments.Development);

            var cliente = await host.ClienteConAsync(Roles.Usuario);

            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/auth/me", TestContext.Current.CancellationToken)).StatusCode);
        }

        [Theory]
        [InlineData(null, 480, "Falta la clave")]
        [InlineData("x", 480, "al menos")]
        [InlineData(HostDePrueba.ClaveJwt, 0, "mayor que cero")]
        public void ValidadorOpcionesJwt_RechazaConfiguracionesInvalidas(string clave, int minutos, string mensaje)
        {
            var resultado = new ValidadorOpcionesJwt().Validate(null, new OpcionesJwt { Clave = clave, MinutosExpiracion = minutos });

            Assert.True(resultado.Failed);
            Assert.Contains(resultado.Failures, f => f.Contains(mensaje));
        }

        #endregion

        #region Matriz de acceso y filtro

        [Theory]
        [InlineData(OperacionEntidad.Alta, EntitySet.Automovil, null, true)]
        [InlineData(OperacionEntidad.Alta, EntitySet.ServicioReparador, null, false)]
        [InlineData(OperacionEntidad.Alta, EntitySet.Mantenimiento, null, false)]
        [InlineData(OperacionEntidad.Alta, EntitySet.Telefono, null, false)]
        [InlineData(OperacionEntidad.Alta, EntitySet.Usuario, null, false)]
        [InlineData(OperacionEntidad.Alta, EntitySet.Pais, null, false)]
        [InlineData(OperacionEntidad.AltaDesdePadre, EntitySet.Automovil, EntitySet.ServicioReparador, true)]
        [InlineData(OperacionEntidad.AltaDesdePadre, EntitySet.ServicioReparador, EntitySet.Mantenimiento, true)]
        [InlineData(OperacionEntidad.AltaDesdePadre, EntitySet.Usuario, EntitySet.Telefono, true)]
        [InlineData(OperacionEntidad.AltaDesdePadre, EntitySet.Usuario, EntitySet.Vehiculo, false)]
        [InlineData(OperacionEntidad.AltaDesdePadre, EntitySet.Reparador, EntitySet.Telefono, false)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.Automovil, null, true)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.ServicioReparador, null, true)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.Mantenimiento, null, true)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.Telefono, null, true)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.Usuario, null, true)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.Reparador, null, false)]
        [InlineData(OperacionEntidad.Modificacion, EntitySet.EntidadReparadora, null, false)]
        [InlineData(OperacionEntidad.Baja, EntitySet.Automovil, null, true)]
        [InlineData(OperacionEntidad.Baja, EntitySet.Telefono, null, true)]
        [InlineData(OperacionEntidad.Baja, EntitySet.Usuario, null, false)]
        [InlineData(OperacionEntidad.Baja, EntitySet.Moneda, null, false)]
        [InlineData(OperacionEntidad.Modificacion, "NoExiste", null, false)]
        public void Politica_RolesPorOperacion(OperacionEntidad operacion, string entitySet, string navegacion, bool usoDiario)
        {
            var roles = new PoliticaAccesoEntidades().Roles(operacion, entitySet, navegacion);

            var esperado = usoDiario ? new[] { Roles.Administrador, Roles.Usuario } : [Roles.Administrador];
            Assert.Equal(esperado, roles);
        }

        [Fact]
        public void Politica_DevuelveListasDeSoloLectura()
        {
            Assert.False(new PoliticaAccesoEntidades().Roles(OperacionEntidad.Alta, EntitySet.Pais) is string[]);
            Assert.False(Roles.Todos is string[]);
        }

        private static readonly Microsoft.OData.Edm.IEdmModel ModeloEdm = new SiMaVehODataModelBuilder(new EntityTypeGetter()).GetEdmModel();

        /// <summary>
        /// Contexto de autorizacion con la ruta OData real de <paramref name="ruta"/> (relativa a /simaveh, o null si no es OData).
        /// </summary>
        private static AuthorizationFilterContext Contexto(string ruta, string metodo, params string[] roles)
        {
            var claims = roles.Select(r => new Claim(ClaimsSeguridad.Rol, r)).Append(new Claim(JwtRegisteredClaimNames.Sub, "1"));
            var http = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Prueba", JwtRegisteredClaimNames.Name, ClaimsSeguridad.Rol))
            };
            http.Request.Method = metodo;
            if (ruta != null)
            {
                var raiz = new Uri($"http://localhost/{UriConstants.PrefijoRutaOData}/");
                http.ODataFeature().Path = new ODataUriParser(ModeloEdm, raiz, new Uri(raiz, ruta)).ParsePath();
            }

            return new AuthorizationFilterContext(new ActionContext(http, new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>());
        }

        [Theory]
        [InlineData("Paises", "POST", Roles.Administrador, true)]
        [InlineData("Paises", "POST", Roles.Usuario, false)]
        [InlineData("Paises", "GET", Roles.Usuario, true)]
        [InlineData("Automoviles", "POST", Roles.Usuario, true)]
        [InlineData("Automoviles(1)", "PATCH", Roles.Usuario, true)]
        [InlineData("Mantenimientos(1)", "DELETE", Roles.Usuario, true)]
        [InlineData("ServiciosReparadores", "POST", Roles.Usuario, false)]
        [InlineData("Automoviles(1)/ServiciosReparadores", "POST", Roles.Usuario, true)]
        [InlineData("ServiciosReparadores(1)/Mantenimientos", "POST", Roles.Usuario, true)]
        [InlineData("Usuarios(1)/Telefonos", "POST", Roles.Usuario, true)]
        [InlineData("Reparadores(1)/Telefonos", "POST", Roles.Usuario, false)]
        [InlineData("Usuarios", "POST", Roles.Usuario, false)]
        [InlineData("Usuarios(1)", "PATCH", Roles.Usuario, true)]
        [InlineData("Usuarios(1)", "DELETE", Roles.Usuario, false)]
        [InlineData("Automoviles(1)/Usuario/$ref", "PUT", Roles.Usuario, true)]
        [InlineData("Marcas(1)/Categorias/$ref", "POST", Roles.Usuario, false)]
        [InlineData("EntidadesReparadoras(1)", "PUT", Roles.Usuario, false)]
        [InlineData("Monedas('ARS')", "DELETE", Roles.Administrador, true)]
        public async Task Filtro_AplicaLaMatrizSegunLaOperacionDeLaRuta(string ruta, string metodo, string rol, bool permitido)
        {
            var contexto = Contexto(ruta, metodo, rol);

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
        public async Task Filtro_NoAfectaPedidosFueraDeOData()
        {
            //Sin ruta OData (ej. POST /auth/cuentas): lo resuelven [Authorize] y la politica por defecto.
            var contexto = Contexto(null, "POST", Roles.Usuario);

            await new FiltroAccesoEntidades(new PoliticaAccesoEntidades()).OnAuthorizationAsync(contexto);

            Assert.Null(contexto.Result);
        }

        [Fact]
        public async Task Filtro_EscrituraOData_SinEntitySet_SoloAdministrador()
        {
            var contexto = Contexto(null, "POST", Roles.Usuario);
            contexto.HttpContext.ODataFeature().Path = new ODataPath(MetadataSegment.Instance);

            await new FiltroAccesoEntidades(new PoliticaAccesoEntidades()).OnAuthorizationAsync(contexto);

            Assert.IsType<ForbidResult>(contexto.Result);
        }

        #endregion

        #region Token

        private class RelojFijo(DateTimeOffset ahora) : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => ahora;
        }

        [Fact]
        public void GeneradorToken_IncluyeClaimsSelloYVencimiento()
        {
            var ahora = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
            var generador = Generador(new OpcionesJwt { Clave = HostDePrueba.ClaveJwt, MinutosExpiracion = 60 }, new RelojFijo(ahora));
            var cuenta = new Cuenta { Id = 7, UserName = "ana", Email = "ana@ejemplo.com", UsuarioId = 42, SecurityStamp = "sello-1" };

            var emitido = generador.Generar(cuenta, [Roles.Usuario]);

            Assert.Equal(ahora.AddMinutes(60), emitido.ExpiraEn);
            var token = new JsonWebToken(emitido.Token);
            Assert.Equal("7", token.Subject);
            Assert.Equal("ana", token.GetClaim(JwtRegisteredClaimNames.Name).Value);
            Assert.Equal("ana@ejemplo.com", token.GetClaim(JwtRegisteredClaimNames.Email).Value);
            Assert.Equal("42", token.GetClaim(ClaimsSeguridad.UsuarioId).Value);
            Assert.Equal("sello-1", token.GetClaim(ClaimsSeguridad.SelloSeguridad).Value);
            Assert.Equal([Roles.Usuario], token.Claims.Where(c => c.Type == ClaimsSeguridad.Rol).Select(c => c.Value));
            Assert.Equal("SiMaVeh", token.Issuer);
            Assert.Equal(ahora.AddMinutes(60).UtcDateTime, token.ValidTo);
        }

        [Fact]
        public void GeneradorToken_SinUsuarioVinculado_NoIncluyeElClaim()
        {
            var token = new JsonWebToken(Generador(new OpcionesJwt { Clave = HostDePrueba.ClaveJwt })
                .Generar(new Cuenta { Id = 1, UserName = "admin" }, [Roles.Administrador]).Token);

            Assert.False(token.TryGetClaim(ClaimsSeguridad.UsuarioId, out _));
        }

        #endregion
    }
}
