using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class AddMarketDataIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Url",
                table: "PiyasaHaberleri",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.Sql("""
                WITH DuplicateNews AS (
                    SELECT
                        Id,
                        ROW_NUMBER() OVER (PARTITION BY Url ORDER BY SonGuncelleme DESC, Id DESC) AS RowNum
                    FROM PiyasaHaberleri
                    WHERE Url IS NOT NULL
                )
                DELETE FROM PiyasaHaberleri
                WHERE Id IN (SELECT Id FROM DuplicateNews WHERE RowNum > 1);
                """);

            migrationBuilder.Sql("""
                WITH DuplicateSummaries AS (
                    SELECT
                        Id,
                        ROW_NUMBER() OVER (PARTITION BY Sembol ORDER BY SonGuncelleme DESC, Id DESC) AS RowNum
                    FROM PiyasaOzetleri
                )
                DELETE FROM PiyasaOzetleri
                WHERE Id IN (SELECT Id FROM DuplicateSummaries WHERE RowNum > 1);
                """);

            migrationBuilder.CreateIndex(
                name: "IX_PiyasaOzetleri_Sembol",
                table: "PiyasaOzetleri",
                column: "Sembol",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PiyasaHaberleri_Url",
                table: "PiyasaHaberleri",
                column: "Url",
                unique: true,
                filter: "[Url] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PiyasaOzetleri_Sembol",
                table: "PiyasaOzetleri");

            migrationBuilder.DropIndex(
                name: "IX_PiyasaHaberleri_Url",
                table: "PiyasaHaberleri");

            migrationBuilder.AlterColumn<string>(
                name: "Url",
                table: "PiyasaHaberleri",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
