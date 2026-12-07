using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiMaVeh.DataAccess.Migrations
{
    /// <summary>
    /// Migracion de datos (sin cambios de modelo): desde la 0.12.0 cada servicio reparador lleva su kilometraje al vehiculo
    /// (solo sube). Esta migracion aplica esa regla una vez a los datos existentes: cada vehiculo pasa a tener, como minimo,
    /// el mayor kilometraje de sus servicios.
    /// </summary>
    public partial class KilometrajeDesdeServicios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "Vehiculos" AS v
                SET "Kilometraje" = s."Maximo"
                FROM (
                    SELECT "VehiculoId", MAX("KilometrajeVehiculo") AS "Maximo"
                    FROM "ServiciosReparadores"
                    WHERE "VehiculoId" IS NOT NULL
                    GROUP BY "VehiculoId"
                ) AS s
                WHERE v."Id" = s."VehiculoId" AND s."Maximo" > v."Kilometraje";
                """);
        }

        /// <inheritdoc />
        /// <remarks>
        /// Sin reversion: no se guarda el kilometraje anterior de cada vehiculo, y el valor actualizado sigue siendo valido.
        /// </remarks>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
