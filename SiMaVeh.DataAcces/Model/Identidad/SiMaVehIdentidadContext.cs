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

        /// <summary>
        /// Tokens de refresco emitidos (solo sus hashes).
        /// </summary>
        public DbSet<SesionRefresco> SesionesRefresco { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Cuenta>().HasIndex(c => c.UsuarioId).IsUnique();

            builder.Entity<SesionRefresco>(sesion =>
            {
                sesion.ToTable("SesionesRefresco");
                sesion.Property(s => s.HashToken).IsRequired().HasMaxLength(SesionRefresco.LargoHash);
                sesion.HasIndex(s => s.HashToken).IsUnique();
                sesion.HasIndex(s => s.Familia);
                sesion.Property(s => s.SelloCuenta).HasMaxLength(256);
                sesion.Property(s => s.ReemplazadaEn).IsConcurrencyToken();
                //Borrar la cuenta borra sus sesiones.
                sesion.HasOne<Cuenta>().WithMany().HasForeignKey(s => s.CuentaId).OnDelete(DeleteBehavior.Cascade);
                sesion.HasOne(s => s.ReemplazadaPor).WithMany().HasForeignKey(s => s.ReemplazadaPorId).OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
