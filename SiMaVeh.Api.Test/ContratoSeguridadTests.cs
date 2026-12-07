using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Contrato;
using SiMaVeh.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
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

        private OpenApiOperation Operacion(string path, OperationType metodo) => Documento.Paths[path].Operations[metodo];

        private static IEnumerable<string> Roles(OpenApiOperation operacion) =>
            operacion.Extensions.TryGetValue(ExtensionesContrato.Roles, out var valor)
                ? ((OpenApiArray)valor).Cast<OpenApiString>().Select(s => s.Value)
                : [];

        private static bool RequiereBearer(OpenApiOperation operacion) =>
            operacion.Security.Any(r => r.Keys.Any(k => k.Reference?.Id == "bearer"));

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
            Assert.False(RequiereBearer(Operacion("/auth/login", OperationType.Post)));
            Assert.False(RequiereBearer(Operacion("/version", OperationType.Get)));
        }

        [Fact]
        public void Lecturas_NoDeclaranRoles()
        {
            Assert.Empty(Roles(Operacion($"{Prefijo}/Paises", OperationType.Get)));
            Assert.False(Operacion($"{Prefijo}/Paises", OperationType.Get).Responses.ContainsKey("403"));
        }

        [Theory]
        [InlineData("/Paises", OperationType.Post, false)]
        [InlineData("/Monedas({Id})", OperationType.Patch, false)]
        [InlineData("/Marcas({Id})/{navigationProperty}/$ref", OperationType.Post, false)]
        [InlineData("/Automoviles", OperationType.Post, true)]
        [InlineData("/Mantenimientos({Id})", OperationType.Delete, true)]
        [InlineData("/ServiciosReparadores({Id})/{navigationProperty}/$ref", OperationType.Put, true)]
        [InlineData("/ServiciosReparadores", OperationType.Post, false)]
        [InlineData("/Mantenimientos", OperationType.Post, false)]
        [InlineData("/Usuarios", OperationType.Post, false)]
        [InlineData("/Usuarios({Id})", OperationType.Patch, true)]
        [InlineData("/Usuarios({Id})", OperationType.Delete, false)]
        [InlineData("/Automoviles({Id})/ServiciosReparadores", OperationType.Post, true)]
        [InlineData("/ServiciosReparadores({Id})/Mantenimientos", OperationType.Post, true)]
        [InlineData("/Usuarios({Id})/Telefonos", OperationType.Post, true)]
        public void Escrituras_DeclaranLosRolesDeLaMatriz(string path, OperationType metodo, bool usoDiario)
        {
            var operacion = Operacion(Prefijo + path, metodo);

            var esperado = usoDiario ? new[] { Constants.Roles.Administrador, Constants.Roles.Usuario } : [Constants.Roles.Administrador];
            Assert.Equal(esperado, Roles(operacion));
            Assert.True(operacion.Responses.ContainsKey("403"));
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
            Assert.Equal(["Administrador", "Usuario"], cuenta.Properties["roles"].Items.Enum.Cast<OpenApiString>().Select(s => s.Value));
            Assert.Equal("RespuestaLogin", Operacion("/auth/login", OperationType.Post).Responses["200"].Content["application/json"].Schema.Reference.Id);
        }

        [Fact]
        public void CambiarPassword_DevuelveUnaSesionNueva()
        {
            var operacion = Operacion("/auth/cambiar-password", OperationType.Post);

            //El cambio invalida el token vigente: responde 200 con un token nuevo (no 204).
            Assert.False(operacion.Responses.ContainsKey("204"));
            Assert.Equal("RespuestaLogin", operacion.Responses["200"].Content["application/json"].Schema.Reference.Id);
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
            var operacion = Operacion("/" + UriConstants.ProximosMantenimientos, OperationType.Get);

            Assert.True(RequiereBearer(operacion));
            Assert.True(operacion.Responses.ContainsKey("401"));
            Assert.True(operacion.Responses.ContainsKey("404"));
            Assert.Empty(Roles(operacion));
            Assert.Equal("vehiculoId", Assert.Single(operacion.Parameters).Name);
            Assert.Equal("ProximoMantenimiento", operacion.Responses["200"].Content["application/json"].Schema.Items.Reference.Id);
            Assert.Equal(["Vencido", "Proximo", "AlDia"], Documento.Components.Schemas["EstadoProximoMantenimiento"].Enum.Cast<OpenApiString>().Select(s => s.Value));
            Assert.Equal("EstadoProximoMantenimiento", Documento.Components.Schemas["ProximoMantenimiento"].Properties["estado"].Reference.Id);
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
            var operacion = Operacion(Prefijo + path, OperationType.Post);

            Assert.EndsWith(tipo, operacion.RequestBody.Content["application/json"].Schema.Reference.Id);
            Assert.EndsWith(tipo, operacion.Responses["201"].Content["application/json"].Schema.Reference.Id);
            Assert.True(operacion.Responses.ContainsKey("404"));
        }
    }
}
