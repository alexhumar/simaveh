using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SiMaVeh.Api.Constants;
using SiMaVeh.Api.Test.Helpers;
using SiMaVeh.Api.Controllers;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Utils;
using SiMaVeh.Api.Utils.Interfaces;
using SiMaVeh.Domain.BusinessLogic.Entities;
using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Test
{
    public class VersionTests
    {
        private class VersionFija : IInformacionVersion
        {
            public string Aplicacion => "SiMaVeh";
            public string Version => "1.2.3";
            public string Build => "1.2.3+abc";
        }

        [Fact]
        public void InformacionVersion_TomaLaVersionDelEnsamblado()
        {
            var informacion = new InformacionVersion();
            var versionEnsamblado = typeof(InformacionVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;

            Assert.Equal("SiMaVeh", informacion.Aplicacion);
            Assert.Equal(versionEnsamblado, informacion.Build);
            Assert.Matches(new Regex(@"^\d+\.\d+\.\d+$"), informacion.Version);
            Assert.StartsWith(informacion.Version, informacion.Build);
            Assert.Equal($"SiMaVeh {informacion.Build}", informacion.ToString());
        }

        [Fact]
        public void InformacionVersion_CoincideConLaVersionDelEnsambladoDeLaApi()
        {
            var version = typeof(InformacionVersion).Assembly.GetName().Version;

            Assert.Equal(version.ToString(3), new InformacionVersion().Version);
        }

        [Fact]
        public void VersionController_Get_DevuelveLaInformacionDeVersion()
        {
            var resultado = Assert.IsType<OkObjectResult>(new VersionController(new VersionFija()).Get());

            using var json = JsonDocument.Parse(JsonSerializer.Serialize(resultado.Value));
            Assert.Equal("SiMaVeh", json.RootElement.GetProperty("aplicacion").GetString());
            Assert.Equal("1.2.3", json.RootElement.GetProperty("version").GetString());
            Assert.Equal("1.2.3+abc", json.RootElement.GetProperty("build").GetString());
        }

        /// <summary>
        /// Host en memoria con la misma configuracion de MVC/OData que Program (sin base de datos),
        /// para verificar que /version convive con las rutas OData.
        /// </summary>
        private static Task<IHost> CrearHostAsync() => HostDePrueba.CrearAsync();

        [Fact]
        public async Task GetVersion_PorHttp_DevuelveLaVersionEnJson()
        {
            using var host = await CrearHostAsync();
            var cliente = host.GetTestClient();

            var respuesta = await cliente.GetAsync("/version", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
            var informacion = new InformacionVersion();
            Assert.Equal("SiMaVeh", json.RootElement.GetProperty("aplicacion").GetString());
            Assert.Equal(informacion.Version, json.RootElement.GetProperty("version").GetString());
            Assert.Equal(informacion.Build, json.RootElement.GetProperty("build").GetString());
        }

        [Fact]
        public async Task GetVersion_NoAfectaLasRutasOData()
        {
            using var host = await CrearHostAsync();
            //$metadata, como el resto de las rutas OData, requiere una cuenta autenticada.
            var cliente = await host.ClienteConAsync(Roles.Usuario);

            var metadata = await cliente.GetAsync($"/{UriConstants.PrefijoRutaOData}/$metadata", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, metadata.StatusCode);
            Assert.Contains("EntitySet Name=\"Paises\"", await metadata.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        }
    }
}
