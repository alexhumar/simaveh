using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SiMaVeh.Api.Seguridad.Interfaces;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using System.Threading;
using System.Threading.Tasks;

namespace SiMaVeh.Api.Inicializacion
{
    /// <summary>
    /// Al iniciar la aplicacion (antes de atender pedidos): aplica las migraciones pendientes del dominio y de Identity,
    /// y crea los roles y el administrador inicial.
    /// </summary>
    /// <remarks>
    /// Se registra en Startup.ConfigureServices, antes que el servidor web, por eso termina antes de aceptar conexiones.
    /// Aplicar migraciones al iniciar no es lo ideal, pero como el modelo no es grande, esta bien.
    /// </remarks>
    public class InicializadorBaseDatos(IServiceScopeFactory scopeFactory, ILogger<InicializadorBaseDatos> logger) : IHostedService
    {
        /// <inheritdoc/>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = scopeFactory.CreateScope();
            var servicios = scope.ServiceProvider;

            await servicios.GetRequiredService<SiMaVehContext>().Database.MigrateAsync(cancellationToken);
            await servicios.GetRequiredService<SiMaVehIdentidadContext>().Database.MigrateAsync(cancellationToken);
            await servicios.GetRequiredService<IInicializadorIdentidad>().InicializarAsync();

            logger.LogInformation("Base de datos inicializada (migraciones del dominio y de Identity aplicadas).");
        }

        /// <inheritdoc/>
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
