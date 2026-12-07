using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.DataAccess.Test.Helpers;
using SiMaVeh.Domain.Models;
using System.Linq;

namespace SiMaVeh.DataAccess.Test.Model
{
    /// <summary>
    /// Migraciones de los dos contextos (dominio e Identity), generadas con el proveedor PostgreSQL sin conectarse a ninguna base.
    /// </summary>
    public class MigracionesTests(ModeloPostgreSql modelo) : IClassFixture<ModeloPostgreSql>
    {
        private const string CodigoInvalido = "VES7​";

        private readonly SiMaVehContext contexto = modelo.Get<SiMaVehContext>();

        /// <summary>
        /// Tablas con datos de seed cuyo Id genera la base (la tabla raiz, en las jerarquias TPT).
        /// </summary>
        public static TheoryData<string> TablasConSeedEIdAutogenerado()
        {
            using var modeloPostgreSql = new ModeloPostgreSql();
            var tablas = modeloPostgreSql.Model.GetEntityTypes()
                .Where(e => e.GetSeedData().Any())
                .Where(e => e.FindPrimaryKey()?.Properties is [{ ValueGenerated: ValueGenerated.OnAdd, ClrType: var tipo }]
                            && (tipo == typeof(long) || tipo == typeof(int)))
                .Select(e => e.GetRootType().GetTableName())
                .Distinct()
                .Order();
            return [.. tablas];
        }

        [Fact]
        public void ModeloDelDominio_NoTieneCambiosSinMigrar()
        {
            //Desde EF Core 9, MigrateAsync falla al iniciar si el modelo difiere del snapshot de las migraciones.
            Assert.False(contexto.Database.HasPendingModelChanges(), "Falta generar una migracion para el contexto del dominio");
        }

        [Fact]
        public void ModeloDeIdentidad_NoTieneCambiosSinMigrar()
        {
            Assert.False(modelo.Get<SiMaVehIdentidadContext>().Database.HasPendingModelChanges(), "Falta generar una migracion para el contexto de Identity");
        }

        [Theory]
        [MemberData(nameof(TablasConSeedEIdAutogenerado))]
        public void SecuenciaDelId_SeSincronizaDespuesDeInsertarLosDatosDeSeed(string tabla)
        {
            var script = contexto.GetService<IMigrator>().GenerateScript();

            var ultimoInsert = script.LastIndexOf($"INSERT INTO \"{tabla}\" ");
            var ultimaSincronizacion = script.LastIndexOf($"setval(pg_get_serial_sequence('\"{tabla}\"', 'Id')");
            Assert.True(ultimoInsert >= 0, $"No hay datos de seed insertados en {tabla}");
            Assert.True(ultimaSincronizacion > ultimoInsert,
                $"La migracion que inserta datos en {tabla} tiene que llamar despues a SincronizarSecuenciaId(\"{tabla}\")");
        }

        [Fact]
        public void Seed_UsaLosDatosCorregidos()
        {
            var monedas = modelo.Model.FindEntityType(typeof(Moneda)).GetSeedData().Select(s => (string)s["Id"]).ToList();
            var dni = modelo.Model.FindEntityType(typeof(TipoDocumento)).GetSeedData().Single(s => (string)s["Nombre"] == "DNI");

            Assert.Contains("VES", monedas);
            Assert.DoesNotContain(CodigoInvalido, monedas);
            Assert.True(((string)dni["Descripcion"]).Length <= 100);
        }
    }
}
