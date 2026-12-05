using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SiMaVeh.DataAccess.Model.Identidad
{
    /// <summary>
    /// Contexto de ASP.NET Identity (cuentas y roles). Separado de <see cref="SiMaVehContext"/> para no mezclar
    /// la autenticacion con el modelo de dominio: usa la misma base de datos, pero con sus propias migraciones
    /// (carpeta MigrationsIdentidad) y su propia tabla de historial de migraciones.
    /// </summary>
    public class SiMaVehIdentidadContext(DbContextOptions<SiMaVehIdentidadContext> options)
        : IdentityDbContext<Cuenta, IdentityRole<long>, long>(options)
    {
        /// <summary>
        /// Tabla de historial de migraciones propia de este contexto.
        /// </summary>
        public const string TablaHistorialMigraciones = "__EFMigrationsHistoryIdentidad";

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Cuenta>().HasIndex(c => c.UsuarioId).IsUnique();
        }
    }
}
