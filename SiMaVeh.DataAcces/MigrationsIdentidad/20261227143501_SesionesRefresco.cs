using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SiMaVeh.DataAccess.MigrationsIdentidad
{
    /// <inheritdoc />
    public partial class SesionesRefresco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SesionesRefresco",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CuentaId = table.Column<long>(type: "bigint", nullable: false),
                    HashToken = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Familia = table.Column<Guid>(type: "uuid", nullable: false),
                    SelloCuenta = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    CreadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiraEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReemplazadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReemplazadaPorId = table.Column<long>(type: "bigint", nullable: true),
                    RevocadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesionesRefresco", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SesionesRefresco_AspNetUsers_CuentaId",
                        column: x => x.CuentaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SesionesRefresco_SesionesRefresco_ReemplazadaPorId",
                        column: x => x.ReemplazadaPorId,
                        principalTable: "SesionesRefresco",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRefresco_CuentaId",
                table: "SesionesRefresco",
                column: "CuentaId");

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRefresco_Familia",
                table: "SesionesRefresco",
                column: "Familia");

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRefresco_HashToken",
                table: "SesionesRefresco",
                column: "HashToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SesionesRefresco_ReemplazadaPorId",
                table: "SesionesRefresco",
                column: "ReemplazadaPorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SesionesRefresco");
        }
    }
}
