using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SiMaVeh.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class TelefonoTexto : Migration
    {
        /// <summary>
        /// El numero de telefono pasa a ser texto (decision del 2026-12-26): admite +, espacios y guiones. Los numeros
        /// cargados pasan tal cual ("44445555"), y ya cumplen el formato nuevo.
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE \"Telefonos\" ALTER COLUMN \"Numero\" TYPE text USING \"Numero\"::text;");

            migrationBuilder.AlterColumn<string>(
                name: "Numero",
                table: "Telefonos",
                type: "text",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <summary>
        /// Vuelve a numero entero: se quitan los separadores y el +; lo que no entra en un entero (o falta) queda en 0.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Telefonos" ALTER COLUMN "Numero" TYPE integer USING (
                    CASE WHEN regexp_replace(coalesce("Numero", ''), '[^0-9]', '', 'g') ~ '^[0-9]{1,9}$'
                        THEN regexp_replace("Numero", '[^0-9]', '', 'g')::integer
                        ELSE 0
                    END);
                """);

            migrationBuilder.AlterColumn<int>(
                name: "Numero",
                table: "Telefonos",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
