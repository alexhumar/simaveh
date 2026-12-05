using Microsoft.EntityFrameworkCore.Migrations;

namespace SiMaVeh.DataAccess.Extensions
{
    /// <summary>
    /// Operaciones de migracion propias de PostgreSQL.
    /// </summary>
    public static class MigrationBuilderSecuenciasExtension
    {
        /// <summary>
        /// Deja la secuencia identity del Id de la tabla lista para entregar el mayor Id cargado + 1 (o 1, si la tabla esta vacia).
        /// </summary>
        /// <remarks>
        /// Los datos de seed (HasData) se insertan con Id fijos y PostgreSQL no avanza la secuencia:
        /// sin esto, la primera alta posterior intentaria usar el Id 1 y fallaria por clave duplicada.
        /// Toda migracion que inserte datos de seed en una tabla con Id autogenerado tiene que llamarlo despues de insertarlos.
        /// </remarks>
        /// <param name="migrationBuilder">Migracion.</param>
        /// <param name="tabla">Nombre de la tabla (la raiz de la jerarquia, en TPT).</param>
        public static void SincronizarSecuenciaId(this MigrationBuilder migrationBuilder, string tabla) =>
            migrationBuilder.Sql(
                $"SELECT setval(pg_get_serial_sequence('\"{tabla}\"', 'Id'), (SELECT COALESCE(MAX(\"Id\"), 0) + 1 FROM \"{tabla}\"), false);");
    }
}
