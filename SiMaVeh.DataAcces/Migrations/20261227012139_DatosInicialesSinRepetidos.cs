using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SiMaVeh.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class DatosInicialesSinRepetidos : Migration
    {
        /// <summary>
        /// Localidad que queda por cada localidad repetida que se borra (mismo nombre y partido).
        /// </summary>
        private static readonly (long Borrada, long Queda)[] Localidades =
        [
            (560, 557), (566, 561), (1652, 1648), (1677, 1673), (1694, 1689),
            (1867, 1864), (1871, 1860), (2497, 2492), (3346, 3341), (3866, 3855)
        ];

        /// <summary>
        /// Marca que queda por cada marca repetida que se borra: 'LAUBER' pasa a 'Lauber' y 'TESLA' a 'Tesla'.
        /// </summary>
        private static readonly (long Borrada, long Queda)[] Marcas = [(268, 267), (342, 523)];

        /// <summary>
        /// Tablas con una clave foranea a Marcas.
        /// </summary>
        private static readonly string[] TablasConMarca = ["FuentesEnergia", "GruposModelo", "Neumaticos", "Recambios"];

        /// <summary>
        /// Los datos iniciales cumplen las reglas de unicidad (decision del 2026-12-26): se borran las marcas y
        /// localidades repetidas. Antes, lo que apunte a una repetida (datos cargados por los usuarios) pasa a la que
        /// queda, y la marca que queda se lleva las categorias de la borrada. Ademas, un nombre pierde un espacio final.
        /// </summary>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (borrada, queda) in Localidades)
            {
                migrationBuilder.Sql($"UPDATE \"Direcciones\" SET \"LocalidadId\" = {queda} WHERE \"LocalidadId\" = {borrada};");
            }

            foreach (var (borrada, queda) in Marcas)
            {
                foreach (var tabla in TablasConMarca)
                {
                    migrationBuilder.Sql($"UPDATE \"{tabla}\" SET \"MarcaId\" = {queda} WHERE \"MarcaId\" = {borrada};");
                }

                migrationBuilder.Sql($"""
                    INSERT INTO "MarcaCategoriaMarca" ("CategoriaMarcaId", "MarcaId")
                    SELECT "CategoriaMarcaId", {queda} FROM "MarcaCategoriaMarca" WHERE "MarcaId" = {borrada}
                    ON CONFLICT DO NOTHING;
                    """);
                migrationBuilder.Sql($"DELETE FROM \"MarcaCategoriaMarca\" WHERE \"MarcaId\" = {borrada};");
            }

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 560L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 566L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 1652L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 1677L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 1694L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 1867L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 1871L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 2497L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 3346L);

            migrationBuilder.DeleteData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 3866L);

            //Los vinculos de las marcas borradas con sus categorias ya se pasaron a la marca que queda.
            migrationBuilder.DeleteData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: 268L);

            migrationBuilder.DeleteData(
                table: "Marcas",
                keyColumn: "Id",
                keyValue: 342L);

            migrationBuilder.UpdateData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 229L,
                column: "Nombre",
                value: "Salazar Mouras");

            //Tesla se lleva la categoria de TESLA: ya la recibio arriba, al pasar los vinculos de la marca borrada.
            migrationBuilder.Sql("""INSERT INTO "MarcaCategoriaMarca" ("CategoriaMarcaId", "MarcaId") VALUES (6, 523) ON CONFLICT DO NOTHING;""");
        }

        /// <summary>
        /// Vuelve a crear las filas repetidas. Lo que se paso a la fila que queda no vuelve.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MarcaCategoriaMarca",
                keyColumns: new[] { "CategoriaMarcaId", "MarcaId" },
                keyValues: new object[] { 6L, 523L });

            migrationBuilder.UpdateData(
                table: "Localidades",
                keyColumn: "Id",
                keyValue: 229L,
                column: "Nombre",
                value: "Salazar Mouras ");

            migrationBuilder.InsertData(
                table: "Localidades",
                columns: new[] { "Id", "CPA", "Nombre", "PartidoId" },
                values: new object[,]
                {
                    { 560L, "", "Mar de Cobo", 80L },
                    { 566L, "", "Santa Clara del Mar", 80L },
                    { 1652L, "", "Chuña Huasi", 213L },
                    { 1677L, "", "Sinsacate", 215L },
                    { 1694L, "", "San Pedro Norte", 216L },
                    { 1867L, "", "Sauce de Luna", 247L },
                    { 1871L, "", "Banderas", 247L },
                    { 2497L, "", "Villa Nidia", 319L },
                    { 3346L, "", "Colonia Gutiérrez", 425L },
                    { 3866L, "", "Caloj", 469L }
                });

            migrationBuilder.InsertData(
                table: "Marcas",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 268L, "LAUBER" },
                    { 342L, "TESLA" }
                });

            migrationBuilder.InsertData(
                table: "MarcaCategoriaMarca",
                columns: new[] { "CategoriaMarcaId", "MarcaId" },
                values: new object[,]
                {
                    { 6L, 268L },
                    { 6L, 342L }
                });
        }
    }
}
