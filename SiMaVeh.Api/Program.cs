using Lamar.Microsoft.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Web;
using SiMaVeh.Api;
using SiMaVeh.Api.Extensions;
using SiMaVeh.Api.Inicializacion;
using SiMaVeh.Api.Model;
using SiMaVeh.Api.Utils;
using SiMaVeh.DataAccess;
using SiMaVeh.DataAccess.Model;
using SiMaVeh.DataAccess.Model.Identidad;
using SiMaVeh.Domain;
using SiMaVeh.Domain.BusinessLogic.Entities;
using System;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
try
{
    logger.Info("{Aplicacion} iniciando.", new InformacionVersion());

    var builder = WebApplication.CreateBuilder(args);

    builder.Logging.ClearProviders().SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
    builder.Host.UseNLog();

    builder.Host.UseLamar((_, registry) =>
    {
        registry.IncludeRegistry<ApiRegistry>();
        registry.IncludeRegistry<DomainRegistry>();
        registry.IncludeRegistry<DataAccessRegistry>();
    });

    //PostgreSQL (Npgsql), con reintentos ante fallas transitorias. Las migraciones de cada contexto viven en su ensamblado.
    var conexion = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<SiMaVehContext>(opciones => opciones
        .UseLazyLoadingProxies()
        .UseNpgsql(conexion, npgsql => npgsql.EnableRetryOnFailure()));

    //Cuentas y roles (ASP.NET Identity): misma base, contexto y migraciones propios.
    builder.Services.AddDbContext<SiMaVehIdentidadContext>(opciones => opciones
        .UseNpgsql(conexion, npgsql => npgsql
            .EnableRetryOnFailure()
            .MigrationsHistoryTable(SiMaVehIdentidadContext.TablaHistorialMigraciones)));

    builder.Services.AgregarSeguridad(builder.Configuration);
    builder.Services.AgregarAvisos(builder.Configuration);
    builder.Services.AgregarOperacion(builder.Configuration);
    builder.Services.AgregarApi(new SiMaVehODataModelBuilder(new EntityTypeGetter()).GetEdmModel());

    //Migraciones (dominio e Identity) y administrador inicial, antes de atender pedidos.
    builder.Services.AddHostedService<InicializadorBaseDatos>();

    var app = builder.Build();

    app.UsarPipelineApi(redirigirHttps: true);

    app.Run();
}
catch (Exception e)
{
    logger.Error(e, "SiMaVeh se ha detenido debido a una excepcion.");
    throw;
}
finally
{
    LogManager.Shutdown();
}
