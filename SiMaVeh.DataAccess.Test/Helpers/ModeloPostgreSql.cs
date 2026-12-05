using Lamar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain;

namespace SiMaVeh.DataAccess.Test.Helpers
{
    /// <summary>
    /// Modelo de EF construido con el proveedor real (Npgsql, PostgreSQL) sin conectarse a ninguna base:
    /// permite verificar tablas, claves, datos de seed y migraciones tal como se generan.
    /// Incluye los contextos del dominio y de Identity, configurados como en Startup.
    /// Se comparte entre los tests de una clase mediante IClassFixture.
    /// </summary>
    public sealed class ModeloPostgreSql : System.IDisposable
    {
        private const string CadenaConexion = "Host=localhost;Database=simaveh";

        private readonly Container container;
        private readonly System.IServiceProvider scope;

        public ModeloPostgreSql()
        {
            container = new Container(x =>
            {
                x.IncludeRegistry<DomainRegistry>();
                x.IncludeRegistry<DataAccessRegistry>();
                x.For<DataAccess.Model.Interfaces.IAlcanceDatos>().Use(new AlcanceDatosDePrueba());
                x.AddDbContext<SiMaVehContext>(o => o.UseLazyLoadingProxies().UseNpgsql(CadenaConexion));
                x.AddDbContext<SiMaVehIdentidadContext>(o => o.UseNpgsql(CadenaConexion,
                    npgsql => npgsql.MigrationsHistoryTable(SiMaVehIdentidadContext.TablaHistorialMigraciones)));
            });
            scope = container.CreateScope().ServiceProvider;
            //El modelo de diseno conserva los datos de seed (el de runtime, optimizado para lectura, no).
            Model = scope.GetRequiredService<SiMaVehContext>().GetService<IDesignTimeModel>().Model;
        }

        /// <summary>
        /// Modelo de diseno del contexto del dominio.
        /// </summary>
        public IModel Model { get; }

        public T Get<T>() => scope.GetRequiredService<T>();

        public void Dispose() => container.Dispose();
    }
}
