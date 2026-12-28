using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;
using SiMaVeh.Api.Constants;
using SiMaVeh.Domain.Validators;
using SiMaVeh.Api.Contrato.Interfaces;
using SiMaVeh.Api.Controllers;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Api.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    /// <summary>
    /// Host compartido por los tests del contrato: se levanta una vez y se lee el documento publicado.
    /// </summary>
    public sealed class ContratoFixture : IAsyncLifetime
    {
        public IHost Host { get; private set; }

        public HttpClient Cliente { get; private set; }

        public string Json { get; private set; }

        public OpenApiDocument Documento { get; private set; }

        public OpenApiDiagnostic Diagnostico { get; private set; }

        /// <summary>
        /// Nombre del esquema al que apunta un $ref (falla si el esquema esta escrito en el lugar).
        /// </summary>
        public static string IdReferencia(IOpenApiSchema esquema) => Assert.IsType<OpenApiSchemaReference>(esquema).Reference.Id;

        public async ValueTask InitializeAsync()
        {
            Host = await HostDePrueba.CrearAsync();
            Cliente = Host.GetTestClient();
            Json = await Cliente.GetStringAsync($"/{UriConstants.ContratoOpenApiJson}", TestContext.Current.CancellationToken);
            (Documento, Diagnostico) = OpenApiDocument.Parse(Json, OpenApiConstants.Json);
        }

        public ValueTask DisposeAsync()
        {
            Cliente.Dispose();
            Host.Dispose();
            return ValueTask.CompletedTask;
        }
    }

    public class ContratoTests(ContratoFixture fixture) : IClassFixture<ContratoFixture>
    {
        private const string Prefijo = "/" + UriConstants.PrefijoRutaOData;

        private readonly ContratoFixture fixture = fixture;

        private OpenApiDocument Documento => fixture.Documento;

        private OpenApiOperation Operacion(string path, HttpMethod metodo)
        {
            Assert.True(Documento.Paths.TryGetValue(path, out var item), $"El contrato no tiene el path {path}");
            Assert.True(item.Operations.TryGetValue(metodo, out var operacion), $"El path {path} no tiene {metodo}");
            return operacion;
        }

        private static IEnumerable<string> NombresDeParametros(OpenApiOperation operacion) =>
            (operacion.Parameters ?? []).Select(p => (p as OpenApiParameterReference)?.Reference.Id ?? p.Name);

        private static IEnumerable<string> Enum(OpenApiOperation operacion, string parametro) =>
            operacion.Parameters.Single(p => p.Name == parametro).Schema.Enum.Select(s => s.GetValue<string>());

        private static string Normalizar(string path) => Regex.Replace(path, @"\{[^}]*\}", "{}");

        #region Publicacion

        [Fact]
        public async Task GetOpenApiJson_PublicaUnDocumentoOpenApiValido()
        {
            var respuesta = await fixture.Cliente.GetAsync($"/{UriConstants.ContratoOpenApiJson}", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal("application/json", respuesta.Content.Headers.ContentType.MediaType);
            Assert.Empty(fixture.Diagnostico.Errors);
            Assert.Equal(OpenApiSpecVersion.OpenApi3_0, fixture.Diagnostico.SpecificationVersion);
        }

        [Fact]
        public void Documento_UsaLaVersionDeLaAplicacion()
        {
            Assert.Equal("SiMaVeh API", Documento.Info.Title);
            Assert.Equal(new InformacionVersion().Version, Documento.Info.Version);
            Assert.Equal("/", Assert.Single(Documento.Servers).Url);
        }

        [Fact]
        public async Task GetOpenApiYaml_PublicaElMismoContrato()
        {
            var respuesta = await fixture.Cliente.GetAsync($"/{UriConstants.ContratoOpenApiYaml}", TestContext.Current.CancellationToken);
            var yaml = await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            var configuracion = new OpenApiReaderSettings();
            configuracion.AddYamlReader();
            var (documentoYaml, diagnostico) = OpenApiDocument.Parse(yaml, OpenApiConstants.Yaml, configuracion);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Empty(diagnostico.Errors);
            Assert.Equal(Documento.Paths.Keys.OrderBy(k => k), documentoYaml.Paths.Keys.OrderBy(k => k));
        }

        [Fact]
        public async Task SwaggerUI_EstaDisponibleYApuntaAlContrato()
        {
            var html = await fixture.Cliente.GetAsync($"/{UriConstants.PrefijoSwaggerUI}/index.html", TestContext.Current.CancellationToken);
            var configuracion = await fixture.Cliente.GetStringAsync($"/{UriConstants.PrefijoSwaggerUI}/index.js", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, html.StatusCode);
            Assert.Equal("text/html", html.Content.Headers.ContentType.MediaType);
            Assert.Contains($"/{UriConstants.ContratoOpenApiJson}", configuracion);
        }

        [Fact]
        public void Generador_ConstruyeElDocumentoUnaSolaVez()
        {
            var generador = fixture.Host.Services.GetRequiredService<IGeneradorContratoOpenApi>();

            Assert.Same(generador.Documento, generador.Documento);
            Assert.Same(generador.ComoJson(), generador.ComoJson());
        }

        #endregion

        [Fact]
        public void ApiRegistry_RegistraElGeneradorComoSingleton()
        {
            //Mismo cableado que Program: servicios de MVC/OData mas el ApiRegistry de Lamar.
            var servicios = new Lamar.ServiceRegistry();
            servicios.AddSingleton<Microsoft.OData.Edm.IEdmModel>(new Model.SiMaVehODataModelBuilder(new Domain.BusinessLogic.Entities.EntityTypeGetter()).GetEdmModel());
            servicios.AddLogging();
            servicios.AddControllers();
            servicios.IncludeRegistry<ApiRegistry>();
            using var contenedor = new Lamar.Container(servicios);

            var generador = contenedor.GetInstance<IGeneradorContratoOpenApi>();

            Assert.Same(generador, contenedor.GetInstance<IGeneradorContratoOpenApi>());
            Assert.NotNull(Microsoft.Extensions.DependencyInjection.ActivatorUtilities.CreateInstance<ContratoController>(contenedor));
        }

        #region Operaciones descriptas

        [Fact]
        public void Contrato_DescribeElCrudDeUnaColeccion()
        {
            Assert.Equal([HttpMethod.Get, HttpMethod.Post], Documento.Paths[$"{Prefijo}/Provincias"].Operations.Keys);
            Assert.Equal([HttpMethod.Get, HttpMethod.Put, HttpMethod.Delete, HttpMethod.Patch],
                Documento.Paths[$"{Prefijo}/Provincias({{Id}})"].Operations.Keys);
            Operacion($"{Prefijo}/Provincias/$count", HttpMethod.Get);
        }

        [Fact]
        public void Contrato_IncluyeOperacionesQueLaConversionDelModeloNoGenera()
        {
            var put = Operacion($"{Prefijo}/Provincias({{Id}})", HttpMethod.Put);
            var nombre = Operacion($"{Prefijo}/Provincias({{Id}})/Nombre", HttpMethod.Get);
            var valor = Operacion($"{Prefijo}/Provincias({{Id}})/Nombre/$value", HttpMethod.Get);

            Assert.Equal("SiMaVeh.Domain.Models.ProvinciaEscritura", ContratoFixture.IdReferencia(put.RequestBody.Content["application/json"].Schema));
            Assert.Contains("204", put.Responses.Keys);
            Assert.Equal(JsonSchemaType.String, nombre.Responses["200"].Content["application/json"].Schema.Properties["value"].Type & ~JsonSchemaType.Null);
            Assert.Contains("text/plain", valor.Responses["200"].Content.Keys);
        }

        [Fact]
        public void Contrato_DescribeLasNavegaciones()
        {
            Assert.Equal("SiMaVeh.Domain.Models.Provincia", ContratoFixture.IdReferencia(Operacion($"{Prefijo}/Partidos({{Id}})/Provincia", HttpMethod.Get).Responses["200"].Content["application/json"].Schema));
            Operacion($"{Prefijo}/Provincias({{Id}})/Partidos", HttpMethod.Get);
            Operacion($"{Prefijo}/Provincias({{Id}})/Partidos/$count", HttpMethod.Get);
        }

        [Fact]
        public void Contrato_RefPostYPut_OfrecenSoloLasNavegacionesQueCorresponden()
        {
            var crear = Operacion($"{Prefijo}/Provincias({{Id}})/{{navigationProperty}}/$ref", HttpMethod.Post);
            var cambiar = Operacion($"{Prefijo}/Provincias({{Id}})/{{navigationProperty}}/$ref", HttpMethod.Put);

            Assert.Equal(["Partidos"], Enum(crear, "navigationProperty"));
            Assert.Equal(["Pais"], Enum(cambiar, "navigationProperty"));
            Assert.Equal("ReferenceCreate", ContratoFixture.IdReferencia(crear.RequestBody.Content["application/json"].Schema));
            Assert.Contains("501", crear.Responses.Keys);
            Assert.Contains("501", cambiar.Responses.Keys);
        }

        [Fact]
        public void Contrato_RefDelete_SoloDondeElControllerLoImplementa()
        {
            //AceitesController sobrescribe DeleteRef; ProvinciasController usa el de GenericController, que responde 501.
            var quitar = Operacion($"{Prefijo}/Aceites({{Id}})/{{navigationProperty}}({{IdRelacionado}})/$ref", HttpMethod.Delete);

            Assert.Equal(["RecomendacionesModeloVehiculo"], Enum(quitar, "navigationProperty"));
            Assert.DoesNotContain(Documento.Paths, p => p.Key.StartsWith($"{Prefijo}/Provincias(") && p.Key.EndsWith("/$ref") && p.Value.Operations.ContainsKey(HttpMethod.Delete));
            Assert.DoesNotContain(Documento.Paths, p => p.Key.EndsWith("/{navigationProperty}/$ref") && p.Value.Operations.ContainsKey(HttpMethod.Delete));
        }

        [Fact]
        public void Contrato_ExcluyeRutasQueNingunControllerAtiende()
        {
            //La conversion del modelo genera navegacion por clave (Partidos({Id1})), pero ningun controller la implementa.
            Assert.DoesNotContain(Documento.Paths.Keys, p => p.Contains("Id1"));
            Assert.DoesNotContain($"{Prefijo}/Provincias({{Id}})/Partidos({{Id1}})", Documento.Paths.Keys);
        }

        [Fact]
        public void Contrato_OpcionesDeConsulta_SoloDondeEstanHabilitadas()
        {
            var aceites = NombresDeParametros(Operacion($"{Prefijo}/Aceites", HttpMethod.Get)).ToList();
            var provincias = NombresDeParametros(Operacion($"{Prefijo}/Provincias", HttpMethod.Get)).ToList();
            var nombre = NombresDeParametros(Operacion($"{Prefijo}/Provincias({{Id}})/Nombre", HttpMethod.Get)).ToList();

            Assert.Contains("filter", provincias);
            Assert.Contains("$expand", provincias);
            Assert.Contains("$select", aceites);
            Assert.DoesNotContain("$expand", aceites);
            Assert.DoesNotContain(Documento.Paths.Values.SelectMany(p => p.Operations.Values).SelectMany(NombresDeParametros), n => n is "search" or "$search");
            Assert.DoesNotContain(nombre, n => n.StartsWith('$') || n is "filter" or "top" or "skip" or "count");
        }

        [Fact]
        public void Contrato_DocumentaErroresDeValidacionYEntidadesInexistentes()
        {
            var post = Operacion($"{Prefijo}/Provincias", HttpMethod.Post);
            var get = Operacion($"{Prefijo}/Provincias({{Id}})", HttpMethod.Get);

            Assert.Equal("ErroresValidacion", ContratoFixture.IdReferencia(post.Responses["400"].Content["application/json"].Schema));
            Assert.Contains("404", get.Responses.Keys);
            Assert.Equal(JsonSchemaType.Array, Documento.Components.Schemas["ErroresValidacion"].Type);
        }

        [Fact]
        public void Contrato_EnlacesYOpcionesDeConsultaInvalidosDeclaranEl400ConLaListaDeMensajes()
        {
            var listado = Operacion($"{Prefijo}/Provincias", HttpMethod.Get);
            var porClave = Operacion($"{Prefijo}/Provincias({{Id}})", HttpMethod.Get);
            var cambiarRef = Operacion($"{Prefijo}/GruposModelo({{Id}})/{{navigationProperty}}/$ref", HttpMethod.Put);
            var agregarRef = Operacion($"{Prefijo}/Marcas({{Id}})/{{navigationProperty}}/$ref", HttpMethod.Post);
            var borrar = Operacion($"{Prefijo}/Provincias({{Id}})", HttpMethod.Delete);

            foreach (var operacion in new[] { listado, porClave, cambiarRef, agregarRef })
            {
                Assert.Equal("ErroresValidacion", ContratoFixture.IdReferencia(operacion.Responses["400"].Content["application/json"].Schema));
            }
            Assert.DoesNotContain("400", borrar.Responses.Keys);
        }

        [Fact]
        public void Contrato_ElBorradoDeUnaEntidadDeclaraEl409ConLaListaDeMensajes()
        {
            var borrar = Operacion($"{Prefijo}/Marcas({{Id}})", HttpMethod.Delete);
            var quitarRef = Operacion($"{Prefijo}/Marcas({{Id}})/{{navigationProperty}}({{IdRelacionado}})/$ref", HttpMethod.Delete);

            Assert.Equal("ErroresValidacion", ContratoFixture.IdReferencia(borrar.Responses["409"].Content["application/json"].Schema));
            Assert.DoesNotContain("409", quitarRef.Responses.Keys);
        }

        [Fact]
        public void Contrato_LaRespuestaDeErrorPorDefectoEsLaListaDeMensajes()
        {
            //El error de OData ({ "error": { ... } }) no lo responde la API: 409 y 500 son la lista de mensajes.
            Assert.Equal("ErroresValidacion", ContratoFixture.IdReferencia(Documento.Components.Responses["error"].Content["application/json"].Schema));
            Assert.DoesNotContain(Documento.Components.Schemas.Keys, k => k.Contains("ODataErrors"));
        }

        [Fact]
        public void Contrato_IncluyeMetadataYVersion()
        {
            Assert.Contains("application/xml", Operacion($"{Prefijo}/$metadata", HttpMethod.Get).Responses["200"].Content.Keys);
            Assert.Equal(["aplicacion", "build", "version"], Operacion("/version", HttpMethod.Get).Responses["200"].Content["application/json"].Schema.Properties.Keys.OrderBy(k => k));
        }

        [Fact]
        public void Contrato_ClavesDeTexto_UsanParametroString()
        {
            var clave = Operacion($"{Prefijo}/Monedas({{Id}})", HttpMethod.Get).Parameters.Single(p => p.In == ParameterLocation.Path);

            Assert.Equal(JsonSchemaType.String, clave.Schema.Type);
        }

        [Fact]
        public void Contrato_CuerposObligatorios()
        {
            var opcionales = Documento.Paths
                .SelectMany(p => p.Value.Operations.Select(o => (Nombre: $"{o.Key} {p.Key}", o.Value.RequestBody)))
                .Where(o => o.RequestBody is { Required: false })
                .Select(o => o.Nombre);

            Assert.Empty(opcionales);
        }

        [Theory]
        [InlineData("/Provincias", "POST", "Provincia")]
        [InlineData("/Provincias({Id})", "PATCH", "Provincia")]
        [InlineData("/Provincias({Id})", "PUT", "Provincia")]
        [InlineData("/Automoviles", "POST", "Automovil")]
        [InlineData("/Automoviles({Id})/ServiciosReparadores", "POST", "ServicioReparador")]
        public void Contrato_AltasYEdiciones_UsanElEsquemaDeEscritura(string path, string metodo, string tipo)
        {
            var cuerpo = Operacion(Prefijo + path, HttpMethod.Parse(metodo)).RequestBody.Content["application/json"].Schema;

            Assert.Equal($"SiMaVeh.Domain.Models.{tipo}Escritura", ContratoFixture.IdReferencia(cuerpo));
        }

        [Fact]
        public void Contrato_EsquemaDeEscritura_EsLaEntidadMasUnEnlacePorRelacionSimple()
        {
            //Las heredadas incluidas (Automovil: las de Vehiculo); las colecciones no van en el cuerpo.
            var escritura = Documento.Components.Schemas["SiMaVeh.Domain.Models.AutomovilEscritura"];

            Assert.Equal("SiMaVeh.Domain.Models.Automovil", ContratoFixture.IdReferencia(escritura.AllOf[0]));
            var enlaces = escritura.AllOf[1].Properties;
            Assert.Equal(["ModeloVehiculo@odata.bind", "Usuario@odata.bind"], enlaces.Keys);
            Assert.All(enlaces.Values, e => Assert.Equal((JsonSchemaType.String, "uri"), (e.Type, e.Format)));
            Assert.Empty(escritura.AllOf[1].Required ?? new HashSet<string>());
        }

        [Fact]
        public void Contrato_EntidadesSinRelacionesSimples_UsanSuEsquema()
        {
            var cuerpo = Operacion($"{Prefijo}/Marcas", HttpMethod.Post).RequestBody.Content["application/json"].Schema;

            Assert.Equal("SiMaVeh.Domain.Models.Marca", ContratoFixture.IdReferencia(cuerpo));
            Assert.DoesNotContain("SiMaVeh.Domain.Models.MarcaEscritura", Documento.Components.Schemas.Keys);
            Assert.DoesNotContain("SiMaVeh.Domain.Models.VehiculoEscritura", Documento.Components.Schemas.Keys);
        }

        [Fact]
        public void Contrato_NavegacionesOpcionales_SonAnyOfDeLaEntidadYUnObjetoNullable()
        {
            //simaveh-ui (openapi/transform.ts) reconoce esta forma para generar el tipo "Entidad | null".
            using var json = JsonDocument.Parse(fixture.Json);
            var usuario = json.RootElement.GetProperty("components").GetProperty("schemas").GetProperty("SiMaVeh.Domain.Models.Vehiculo")
                .GetProperty("properties").GetProperty("Usuario").GetProperty("anyOf");

            Assert.Equal("""[{"$ref":"#/components/schemas/SiMaVeh.Domain.Models.Usuario"},{"type":"object","nullable":true}]""", JsonSerializer.Serialize(usuario));
            Assert.DoesNotContain("\"enum\":[null]", JsonSerializer.Serialize(json.RootElement));
        }

        [Fact]
        public void Contrato_ColeccionesPublicanElTamanioDePagina()
        {
            static int? Tamanio(OpenApiOperation operacion) =>
                operacion.Extensions?.TryGetValue(ExtensionesContrato.TamanioPagina, out var e) == true
                    ? ((JsonNodeExtension)e).Node.GetValue<int>()
                    : null;

            Assert.Equal(ODataQueryConstants.PageSize, Tamanio(Operacion($"{Prefijo}/Provincias", HttpMethod.Get)));
            Assert.Equal(ODataQueryConstants.PageSize, Tamanio(Operacion($"{Prefijo}/ModelosVehiculo({{Id}})/RepuestosRecomendados", HttpMethod.Get)));
            //Una entidad, un getter simple o una escritura no paginan.
            Assert.Null(Tamanio(Operacion($"{Prefijo}/Provincias({{Id}})", HttpMethod.Get)));
            Assert.Null(Tamanio(Operacion($"{Prefijo}/Provincias({{Id}})/Nombre", HttpMethod.Get)));
            Assert.Null(Tamanio(Operacion($"{Prefijo}/Provincias", HttpMethod.Post)));
        }

        [Fact]
        public async Task TopMayorQueElTamanioDePagina_DevuelveEseTamanioYUnNextLink()
        {
            //Lo que publica x-simaveh-tamanio-pagina es lo que aplica la API.
            await fixture.Host.EnDominioAsync(async ctx =>
            {
                ctx.AddRange(Enumerable.Range(0, ODataQueryConstants.PageSize + 5).Select(i => new Domain.Models.Marca { Nombre = $"Pagina {i}" }));
                await ctx.SaveChangesAsync(TestContext.Current.CancellationToken);
                return true;
            });
            using var admin = await fixture.Host.ClienteConAsync(Roles.Administrador);

            var json = JsonDocument.Parse(await admin.GetStringAsync($"{Prefijo}/Marcas?$top=50&$count=true", TestContext.Current.CancellationToken)).RootElement;

            Assert.Equal(ODataQueryConstants.PageSize, json.GetProperty("value").GetArrayLength());
            Assert.True(json.GetProperty("@odata.count").GetInt64() > ODataQueryConstants.PageSize);
            Assert.Contains("$skip=" + ODataQueryConstants.PageSize, json.GetProperty("@odata.nextLink").GetString());
        }

        [Fact]
        public void Contrato_OperationIdsUnicos()
        {
            var ids = Documento.Paths.Values.SelectMany(p => p.Operations.Values).Select(o => o.OperationId).ToList();

            Assert.All(ids, id => Assert.False(string.IsNullOrWhiteSpace(id)));
            Assert.Equal(ids.Count, ids.Distinct().Count());
        }

        #endregion

        #region Reglas de validacion

        //Se leen del JSON publicado: es lo que interpretan los clientes (simaveh-ui).
        private JsonElement Esquema(string tipo)
        {
            using var json = JsonDocument.Parse(fixture.Json);
            var esquema = json.RootElement.GetProperty("components").GetProperty("schemas").GetProperty($"SiMaVeh.Domain.Models.{tipo}").Clone();

            //En un tipo derivado, las propiedades propias estan en la parte del allOf que no es el $ref al tipo base.
            return esquema.TryGetProperty("allOf", out var partes) ? partes.EnumerateArray().Single(p => p.TryGetProperty("properties", out _)) : esquema;
        }

        private JsonElement Propiedad(string tipo, string propiedad) => Esquema(tipo).GetProperty("properties").GetProperty(propiedad);

        private static string Compacto(JsonElement elemento) => JsonSerializer.Serialize(elemento);

        [Theory]
        [InlineData("Marca", "Nombre")]
        [InlineData("Automovil", "Patente")]
        [InlineData("Persona", "NumeroDocumento")]
        [InlineData("TargetMantenimiento", "Descripcion")]
        public void Contrato_TextosObligatorios_NoSonNullableYPidenUnCaracter(string tipo, string propiedad)
        {
            var esquema = Propiedad(tipo, propiedad);

            Assert.False(esquema.TryGetProperty("nullable", out _));
            Assert.Equal(1, esquema.GetProperty("minLength").GetInt32());
        }

        [Fact]
        public void Contrato_TextosOpcionales_SiguenSiendoNullable()
        {
            var color = Propiedad("Automovil", "CodigoColorPintura");

            Assert.True(color.GetProperty("nullable").GetBoolean());
            Assert.False(color.TryGetProperty("minLength", out _));
        }

        [Fact]
        public void Contrato_ReglasDelTipoBase_EstanEnElEsquemaBase()
        {
            //ValidadorAceite incluye ValidadorTargetMantenimiento: Nombre se declara (y se valida) en TargetMantenimiento.
            Assert.Equal(1, Propiedad("TargetMantenimiento", "Nombre").GetProperty("minLength").GetInt32());
            Assert.False(Esquema("Aceite").GetProperty("properties").TryGetProperty("Nombre", out _));
        }

        [Fact]
        public void Contrato_MayorQue_EsUnMinimoExclusivo()
        {
            Assert.Equal("""{"minimum":0,"exclusiveMinimum":true,"type":"number","format":"decimal"}""", Compacto(Propiedad("ServicioReparador", "KilometrajeVehiculo")));
            //En los enteros reemplaza el minimo del rango del tipo y conserva el maximo.
            var anio = Propiedad("Vehiculo", "AnioFabricacion");
            Assert.Equal(1890, anio.GetProperty("minimum").GetInt32());
            Assert.True(anio.GetProperty("exclusiveMinimum").GetBoolean());
            Assert.Equal(int.MaxValue, anio.GetProperty("maximum").GetInt32());
        }

        [Fact]
        public void Contrato_MayorOIgual_EsUnMinimo()
        {
            Assert.Equal("""{"minimum":0,"type":"number","format":"decimal"}""", Compacto(Propiedad("Vehiculo", "Kilometraje")));
        }

        [Fact]
        public void Contrato_PlazosOpcionales_TienenMinimoYSiguenSiendoNullable()
        {
            var dias = Propiedad("PeriodicidadMantenimiento", "Dias");

            Assert.True(dias.GetProperty("nullable").GetBoolean());
            Assert.Equal(0, dias.GetProperty("minimum").GetInt32());
            Assert.True(dias.GetProperty("exclusiveMinimum").GetBoolean());
        }

        [Fact]
        public void Contrato_LargoMaximo()
        {
            var descripcion = Propiedad("TipoDocumento", "Descripcion");

            Assert.Equal(100, descripcion.GetProperty("maxLength").GetInt32());
            Assert.True(descripcion.GetProperty("nullable").GetBoolean());
        }

        [Theory]
        [InlineData("Automovil", "Patente", ValidadorAutomovil.PatronPatente, ValidadorAutomovil.MensajePatente)]
        [InlineData("Localidad", "CPA", ValidadorLocalidad.PatronCPA, ValidadorLocalidad.MensajeCPA)]
        [InlineData("Moneda", "Id", ValidadorMoneda.PatronCodigo, ValidadorMoneda.MensajeCodigo)]
        [InlineData("Telefono", "Numero", ValidadorTelefono.PatronNumero, ValidadorTelefono.MensajeNumero)]
        public void Contrato_Formato_EsUnPatternConSuMensaje(string tipo, string nombre, string patron, string mensaje)
        {
            var propiedad = Propiedad(tipo, nombre);

            Assert.Equal(patron, propiedad.GetProperty("pattern").GetString());
            Assert.Equal(mensaje, propiedad.GetProperty(ExtensionesContrato.MensajePatron).GetString());
        }

        [Theory]
        [InlineData("Automovil", "Patente", true)]
        [InlineData("Localidad", "CPA", true)]
        [InlineData("Moneda", "Id", true)]
        [InlineData("Telefono", "Numero", false)]
        [InlineData("Marca", "Nombre", false)]
        public void Contrato_PropiedadesQueSeGuardanEnMayusculas_EstanMarcadas(string tipo, string nombre, bool enMayusculas)
        {
            var marcada = Propiedad(tipo, nombre).TryGetProperty(ExtensionesContrato.Mayusculas, out var valor) && valor.GetBoolean();

            Assert.Equal(enMayusculas, marcada);
        }

        [Fact]
        public void Contrato_TelefonoEsTextoObligatorioDeHasta20Caracteres()
        {
            var numero = Propiedad("Telefono", "Numero");

            Assert.Equal("string", numero.GetProperty("type").GetString());
            Assert.Equal(20, numero.GetProperty("maxLength").GetInt32());
            Assert.Equal(1, numero.GetProperty("minLength").GetInt32());
            Assert.False(numero.TryGetProperty("nullable", out var nullable) && nullable.GetBoolean());
        }

        [Fact]
        public void Contrato_FormatoQueDependeDeOtraEntidad_NoSePublica()
        {
            //El formato del DNI depende del tipo de documento (regla condicional): solo lo controla la API.
            Assert.False(Propiedad("Persona", "NumeroDocumento").TryGetProperty("pattern", out _));
            //El codigo postal es opcional.
            Assert.True(Propiedad("Localidad", "CPA").GetProperty("nullable").GetBoolean());
        }

        [Fact]
        public void Contrato_ComparacionEntrePropiedades_EsUnaExtensionDeLaPropiedad()
        {
            Assert.Equal("""[{"operador":"mayorOIgual","propiedad":"FechaInicio"}]""",
                Compacto(Propiedad("ServicioReparador", "FechaFin").GetProperty(ExtensionesContrato.Comparaciones)));
            Assert.Equal("""[{"operador":"menorOIgual","propiedad":"FechaFin"}]""",
                Compacto(Propiedad("ServicioReparador", "FechaInicio").GetProperty(ExtensionesContrato.Comparaciones)));
        }

        [Fact]
        public void Contrato_AlMenosUno_EsUnaExtensionDelEsquema()
        {
            var regla = Assert.Single(Esquema("PeriodicidadMantenimiento").GetProperty(ExtensionesContrato.AlMenosUno).EnumerateArray());

            Assert.Equal(["Kilometros", "Dias", "Meses", "Anios"], regla.GetProperty("propiedades").EnumerateArray().Select(p => p.GetString()));
            Assert.Equal(Domain.Validators.ValidadorPeriodicidadMantenimiento.PropiedadPlazos, regla.GetProperty("nombre").GetString());
            Assert.Equal(Domain.Validators.ValidadorPeriodicidadMantenimiento.MensajeSinPlazos, regla.GetProperty("mensaje").GetString());
        }

        [Fact]
        public void Contrato_ReglasSinValidador_NoCambianElEsquema()
        {
            //EsDefault no tiene reglas; MontoManoObra tampoco (sin minimo).
            Assert.Equal("""{"type":"boolean"}""", Compacto(Propiedad("PeriodicidadMantenimiento", "EsDefault")));
            Assert.Equal("""{"type":"number","format":"decimal"}""", Compacto(Propiedad("ServicioReparador", "MontoManoObra")));
        }

        #endregion

        #region Consistencia con el router

        private sealed record Ruta(string Plantilla, string Metodo, ControllerActionDescriptor Accion);

        private IEnumerable<Ruta> RutasODataRegistradas() =>
            fixture.Host.Services.GetRequiredService<IActionDescriptorCollectionProvider>().ActionDescriptors.Items
                .OfType<ControllerActionDescriptor>()
                .Where(a => a.AttributeRouteInfo?.Template is string t && (t == UriConstants.PrefijoRutaOData || t.StartsWith(UriConstants.PrefijoRutaOData + "/")))
                .SelectMany(a => a.EndpointMetadata.OfType<HttpMethodMetadata>().SelectMany(m => m.HttpMethods).Select(m => new Ruta("/" + a.AttributeRouteInfo.Template, m, a)));

        [Fact]
        public void CadaOperacionDelContrato_CorrespondeAUnaRutaRegistrada()
        {
            var rutas = RutasODataRegistradas().ToList();

            //Solo las rutas OData: /version y /auth/* se describen a mano (ver ContratoSeguridadTests).
            foreach (var (path, item) in Documento.Paths.Where(p => p.Key.StartsWith(Prefijo)))
            {
                foreach (var metodo in item.Operations.Keys)
                {
                    Assert.True(rutas.Any(r => r.Metodo.Equals(metodo.ToString(), StringComparison.OrdinalIgnoreCase) && Normalizar(r.Plantilla) == Normalizar(path)),
                        $"{metodo} {path} no corresponde a ninguna ruta registrada");
                }
            }
        }

        [Fact]
        public void CadaRutaRegistrada_EstaEnElContrato_SalvoLasExclusionesDocumentadas()
        {
            static bool ClaveComoSegmento(string plantilla) => plantilla.Split('/').Any(s => s is "{key}" or "{relatedKey}");
            static bool DeleteRefHeredado(ControllerActionDescriptor a) => a.MethodInfo.Name == "DeleteRef"
                && a.MethodInfo.DeclaringType.IsGenericType && a.MethodInfo.DeclaringType.GetGenericTypeDefinition() == typeof(GenericController<,>);

            var contrato = Documento.Paths
                .SelectMany(p => p.Value.Operations.Keys.Select(m => (Path: Normalizar(p.Key), Metodo: m.ToString().ToUpperInvariant())))
                .ToHashSet();

            var faltantes = RutasODataRegistradas()
                .Where(r => !ClaveComoSegmento(r.Plantilla) && !DeleteRefHeredado(r.Accion))
                .Where(r => !contrato.Contains((Normalizar(r.Plantilla), r.Metodo.ToUpperInvariant())))
                //Un $ref se omite solo si la entidad no tiene navegaciones del tipo que corresponde al verbo.
                .Where(r => !r.Plantilla.EndsWith("/$ref"))
                .Select(r => $"{r.Metodo} {r.Plantilla}")
                .ToList();

            Assert.True(faltantes.Count == 0, "Rutas registradas sin describir: " + string.Join(", ", faltantes));
        }

        #endregion
    }
}
