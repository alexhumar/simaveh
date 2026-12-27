using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato;
using SiMaVeh.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Seguridad en el contrato OpenAPI: esquema bearer, 401/403, roles por operacion y rutas de /auth.
    /// </summary>
    public class ContratoSeguridadTests(ContratoFixture fixture) : IClassFixture<ContratoFixture>
    {
        private const string Prefijo = "/" + UriConstants.PrefijoRutaOData;

        private OpenApiDocument Documento => fixture.Documento;

        private OpenApiOperation Operacion(string path, HttpMethod metodo) => Documento.Paths[path].Operations[metodo];

        private static IEnumerable<string> Roles(OpenApiOperation operacion) =>
            operacion.Extensions?.TryGetValue(ExtensionesContrato.Roles, out var valor) == true
                ? ((JsonNodeExtension)valor).Node.AsArray().Select(s => s.GetValue<string>())
                : [];

        private static bool RequiereBearer(OpenApiOperation operacion) =>
            operacion.Security?.Any(r => r.Keys.Any(k => k.Reference.Id == "bearer")) == true;

        [Fact]
        public void Contrato_DeclaraElEsquemaBearer()
        {
            var esquema = Documento.Components.SecuritySchemes["bearer"];

            Assert.Equal(SecuritySchemeType.Http, esquema.Type);
            Assert.Equal("bearer", esquema.Scheme);
            Assert.Equal("JWT", esquema.BearerFormat);
        }

        [Fact]
        public void OperacionesOData_RequierenAutenticacion()
        {
            foreach (var (path, item) in Documento.Paths.Where(p => p.Key.StartsWith(Prefijo)))
            {
                foreach (var (metodo, operacion) in item.Operations)
                {
                    Assert.True(RequiereBearer(operacion), $"{metodo} {path} no declara el esquema bearer");
                    Assert.True(operacion.Responses.ContainsKey("401"), $"{metodo} {path} no documenta el 401");
                }
            }
        }

        [Fact]
        public void OperacionesAnonimas_NoRequierenAutenticacion()
        {
            Assert.False(RequiereBearer(Operacion("/auth/login", HttpMethod.Post)));
            Assert.False(RequiereBearer(Operacion("/version", HttpMethod.Get)));
            //Se usan con el token de acceso ya vencido.
            Assert.False(RequiereBearer(Operacion("/auth/refrescar", HttpMethod.Post)));
            Assert.False(RequiereBearer(Operacion("/auth/cerrar-sesion", HttpMethod.Post)));
        }

        [Fact]
        public void Lecturas_NoDeclaranRoles()
        {
            Assert.Empty(Roles(Operacion($"{Prefijo}/Paises", HttpMethod.Get)));
            Assert.False(Operacion($"{Prefijo}/Paises", HttpMethod.Get).Responses.ContainsKey("403"));
        }

        [Theory]
        [InlineData("/Paises", "POST", false)]
        [InlineData("/Monedas({Id})", "PATCH", false)]
        [InlineData("/Marcas({Id})/{navigationProperty}/$ref", "POST", false)]
        [InlineData("/Automoviles", "POST", true)]
        [InlineData("/Mantenimientos({Id})", "DELETE", true)]
        [InlineData("/ServiciosReparadores({Id})/{navigationProperty}/$ref", "PUT", true)]
        [InlineData("/ServiciosReparadores", "POST", false)]
        [InlineData("/Mantenimientos", "POST", false)]
        [InlineData("/Usuarios", "POST", false)]
        [InlineData("/Usuarios({Id})", "PATCH", true)]
        [InlineData("/Usuarios({Id})", "DELETE", false)]
        [InlineData("/Automoviles({Id})/ServiciosReparadores", "POST", true)]
        [InlineData("/ServiciosReparadores({Id})/Mantenimientos", "POST", true)]
        [InlineData("/Usuarios({Id})/Telefonos", "POST", true)]
        public void Escrituras_DeclaranLosRolesDeLaMatriz(string path, string metodo, bool usoDiario)
        {
            var operacion = Operacion(Prefijo + path, HttpMethod.Parse(metodo));

            var esperado = usoDiario ? new[] { Constants.Roles.Administrador, Constants.Roles.Usuario } : [Constants.Roles.Administrador];
            Assert.Equal(esperado, Roles(operacion));
            Assert.True(operacion.Responses.ContainsKey("403"));
        }

        [Theory]
        [InlineData(EntitySet.EquipamientoAirbag)]
        [InlineData(EntitySet.UbicacionPieza)]
        public void CatalogosCalculados_NingunRolEscribe(string conjunto)
        {
            //Solo lectura (decision del 2026-12-26): las escrituras declaran la lista de roles vacia, y el front no las ofrece.
            var escrituras = Documento.Paths
                .Where(p => p.Key == $"{Prefijo}/{conjunto}" || p.Key.StartsWith($"{Prefijo}/{conjunto}("))
                .SelectMany(p => p.Value.Operations.Where(o => o.Key != HttpMethod.Get).Select(o => (Path: p.Key, Metodo: o.Key, Operacion: o.Value)))
                .ToList();

            Assert.NotEmpty(escrituras);
            foreach (var (path, metodo, operacion) in escrituras)
            {
                Assert.True(operacion.Extensions?.ContainsKey(ExtensionesContrato.Roles) == true, $"{metodo} {path} no declara roles");
                Assert.Empty(Roles(operacion));
                Assert.True(operacion.Responses.ContainsKey("403"), $"{metodo} {path} no documenta el 403");
            }
        }

        [Fact]
        public void Cuentas_SoloAdministrador()
        {
            foreach (var path in Documento.Paths.Keys.Where(p => p.StartsWith("/auth/cuentas")))
            {
                foreach (var operacion in Documento.Paths[path].Operations.Values)
                {
                    Assert.Equal([Constants.Roles.Administrador], Roles(operacion));
                    Assert.True(RequiereBearer(operacion));
                }
            }
        }

        [Fact]
        public void Auth_DescribeLosEsquemas()
        {
            var cuenta = Documento.Components.Schemas["Cuenta"];

            Assert.Equal(["bloqueada", "debeCambiarPassword", "email", "id", "roles", "usuario", "usuarioId"], cuenta.Properties.Keys.OrderBy(k => k, StringComparer.Ordinal));
            Assert.Equal(["Administrador", "Usuario"], cuenta.Properties["roles"].Items.Enum.Select(s => s.GetValue<string>()));
            Assert.Equal("RespuestaLogin", ContratoFixture.IdReferencia(Operacion("/auth/login", HttpMethod.Post).Responses["200"].Content["application/json"].Schema));
        }

        [Fact]
        public void RespuestaLogin_IncluyeElTokenDeRefresco_YRefrescarLaDevuelve()
        {
            var respuesta = Documento.Components.Schemas["RespuestaLogin"];
            var refrescar = Operacion("/auth/refrescar", HttpMethod.Post);

            Assert.Equal(["cuenta", "expiraEn", "token", "tokenRefresco", "tokenRefrescoExpiraEn"], respuesta.Required.OrderBy(k => k, StringComparer.Ordinal));
            Assert.Equal("SolicitudRefresco", ContratoFixture.IdReferencia(refrescar.RequestBody.Content["application/json"].Schema));
            Assert.Equal("RespuestaLogin", ContratoFixture.IdReferencia(refrescar.Responses["200"].Content["application/json"].Schema));
            Assert.Contains("401", refrescar.Responses.Keys);
            Assert.Equal(["204"], Operacion("/auth/cerrar-sesion", HttpMethod.Post).Responses.Keys);
        }

        [Fact]
        public void CambiarPassword_DevuelveUnaSesionNueva()
        {
            var operacion = Operacion("/auth/cambiar-password", HttpMethod.Post);

            //El cambio invalida el token vigente: responde 200 con un token nuevo (no 204).
            Assert.False(operacion.Responses.ContainsKey("204"));
            Assert.Equal("RespuestaLogin", ContratoFixture.IdReferencia(operacion.Responses["200"].Content["application/json"].Schema));
        }

        [Fact]
        public void Generador_ResuelveLosDescriptoresComoSingletons()
        {
            using var contenedor = new Lamar.Container(new ApiRegistry());

            Assert.Same(contenedor.GetInstance<Contrato.Interfaces.IDescriptorSeguridadContrato>(), contenedor.GetInstance<Contrato.Interfaces.IDescriptorSeguridadContrato>());
            Assert.Same(contenedor.GetInstance<Contrato.Interfaces.IDescriptorContratoAutenticacion>(), contenedor.GetInstance<Contrato.Interfaces.IDescriptorContratoAutenticacion>());
            Assert.Same(contenedor.GetInstance<Contrato.Interfaces.IDescriptorContratoProximosMantenimientos>(), contenedor.GetInstance<Contrato.Interfaces.IDescriptorContratoProximosMantenimientos>());
        }

        private static string Normalizar(string path) => Regex.Replace(path, @"\{[^}]*\}", "{}");

        private IEnumerable<(string Path, string Metodo)> RutasAuthRegistradas() => RutasRegistradas("auth");

        private IEnumerable<(string Path, string Metodo)> RutasRegistradas(string prefijo) =>
            fixture.Host.Services.GetRequiredService<IActionDescriptorCollectionProvider>().ActionDescriptors.Items
                .OfType<ControllerActionDescriptor>()
                .Where(a => a.AttributeRouteInfo?.Template is string t && t.StartsWith(prefijo))
                .SelectMany(a => a.EndpointMetadata.OfType<HttpMethodMetadata>().SelectMany(m => m.HttpMethods)
                    .Select(m => (Normalizar("/" + Regex.Replace(a.AttributeRouteInfo.Template, @"\{(\w+)(:\w+)?\}", "{$1}")), m.ToUpperInvariant())));

        [Fact]
        public void RutasDeAuth_ContratoYControllersCoinciden()
        {
            var registradas = RutasAuthRegistradas().ToHashSet();
            var contrato = Documento.Paths.Where(p => p.Key.StartsWith("/auth"))
                .SelectMany(p => p.Value.Operations.Keys.Select(m => (Normalizar(p.Key), m.ToString().ToUpperInvariant())))
                .ToHashSet();

            Assert.Equal(registradas.OrderBy(r => r.ToString()), contrato.OrderBy(r => r.ToString()));
        }

        [Fact]
        public void ProximosMantenimientos_ContratoYControllerCoinciden()
        {
            var registradas = RutasRegistradas(UriConstants.ProximosMantenimientos).ToHashSet();
            var contrato = Documento.Paths.Where(p => p.Key.StartsWith("/" + UriConstants.ProximosMantenimientos))
                .SelectMany(p => p.Value.Operations.Keys.Select(m => (Normalizar(p.Key), m.ToString().ToUpperInvariant())))
                .ToHashSet();

            Assert.Equal([("/" + UriConstants.ProximosMantenimientos, "GET")], registradas);
            Assert.Equal(registradas, contrato);
        }

        [Fact]
        public void ProximosMantenimientos_RequiereSesionYDescribeLosEsquemas()
        {
            var operacion = Operacion("/" + UriConstants.ProximosMantenimientos, HttpMethod.Get);

            Assert.True(RequiereBearer(operacion));
            Assert.True(operacion.Responses.ContainsKey("401"));
            Assert.True(operacion.Responses.ContainsKey("404"));
            Assert.Empty(Roles(operacion));
            Assert.Equal("vehiculoId", Assert.Single(operacion.Parameters).Name);
            Assert.Equal("ProximoMantenimiento", ContratoFixture.IdReferencia(operacion.Responses["200"].Content["application/json"].Schema.Items));
            Assert.Equal(["Vencido", "Proximo", "AlDia"], Documento.Components.Schemas["EstadoProximoMantenimiento"].Enum.Select(s => s.GetValue<string>()));
            Assert.Equal("EstadoProximoMantenimiento", ContratoFixture.IdReferencia(Documento.Components.Schemas["ProximoMantenimiento"].Properties["estado"]));
        }

        [Fact]
        public void OperationIds_SiguenUnicos()
        {
            var ids = Documento.Paths.Values.SelectMany(p => p.Operations.Values).Select(o => o.OperationId).ToList();

            Assert.Equal(ids.Count, ids.Distinct().Count());
            Assert.Contains("Auth.Login", ids);
            Assert.Contains("Cuentas.CreateCuenta", ids);
            Assert.Contains("ProximosMantenimientos.ListProximosMantenimientos", ids);
        }

        [Fact]
        public void EntitySetsDeUsoDiario_ConocidosPorLaMatriz()
        {
            //Si se renombra un entity set de uso diario, la matriz tiene que acompanar.
            foreach (var set in new[] { EntitySet.Automovil, EntitySet.ServicioReparador, EntitySet.Mantenimiento, EntitySet.Telefono, EntitySet.Usuario })
            {
                Assert.True(Documento.Paths.ContainsKey($"{Prefijo}/{set}"), $"No existe el entity set {set}");
            }
        }

        [Theory]
        [InlineData("/Automoviles({Id})/ServiciosReparadores", "ServicioReparador")]
        [InlineData("/ServiciosReparadores({Id})/Mantenimientos", "Mantenimiento")]
        [InlineData("/Usuarios({Id})/Telefonos", "Telefono")]
        public void AltasDesdeElPadre_DescribenCuerpoYRespuesta(string path, string tipo)
        {
            var operacion = Operacion(Prefijo + path, HttpMethod.Post);

            //El cuerpo es el de escritura: las demas relaciones simples van como enlaces (la del padre la fija la ruta).
            Assert.EndsWith(tipo + "Escritura", ContratoFixture.IdReferencia(operacion.RequestBody.Content["application/json"].Schema));
            Assert.EndsWith(tipo, ContratoFixture.IdReferencia(operacion.Responses["201"].Content["application/json"].Schema));
            Assert.True(operacion.Responses.ContainsKey("404"));
        }
    }
}
