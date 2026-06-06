using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class AddWalletPortfolioModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [name] = N'IX_KullaniciPortfoy_UserId'
                      AND [object_id] = OBJECT_ID(N'[KullaniciPortfoy]')
                )
                BEGIN
                    DROP INDEX [IX_KullaniciPortfoy_UserId] ON [KullaniciPortfoy];
                END
                """);

            migrationBuilder.AlterColumn<decimal>(
                name: "OrtalamaMaliyet",
                table: "KullaniciPortfoy",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Fiyat",
                table: "IslemGecmisi",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "GerceklesenKarZarar",
                table: "IslemGecmisi",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "KullaniciCuzdan",
                columns: table => new
                {
                    KullaniciId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CashBalance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciCuzdan", x => x.KullaniciId);
                    table.ForeignKey(
                        name: "FK_KullaniciCuzdan_KullaniciGiris_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                INSERT INTO [KullaniciCuzdan] ([KullaniciId], [CashBalance])
                SELECT [UserId], [SimulationBalance]
                FROM [KullaniciBilgileri] AS [p]
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM [KullaniciCuzdan] AS [c]
                    WHERE [c].[KullaniciId] = [p].[UserId]
                );
                """);

            migrationBuilder.Sql("""
                ;WITH [WeightedPositions] AS (
                    SELECT
                        [UserId],
                        [Sembol],
                        SUM([Miktar]) AS [TotalMiktar],
                        CAST(
                            CASE
                                WHEN SUM([Miktar]) = 0 THEN 0
                                ELSE SUM(CAST([Miktar] AS decimal(18,6)) * [OrtalamaMaliyet]) / SUM(CAST([Miktar] AS decimal(18,6)))
                            END AS decimal(18,6)
                        ) AS [WeightedAverageCost],
                        MIN([Id]) AS [KeepId]
                    FROM [KullaniciPortfoy]
                    GROUP BY [UserId], [Sembol]
                    HAVING COUNT(*) > 1
                )
                UPDATE [p]
                SET
                    [p].[Miktar] = [w].[TotalMiktar],
                    [p].[OrtalamaMaliyet] = [w].[WeightedAverageCost]
                FROM [KullaniciPortfoy] AS [p]
                INNER JOIN [WeightedPositions] AS [w] ON [p].[Id] = [w].[KeepId];

                ;WITH [DuplicatePositions] AS (
                    SELECT
                        [Id],
                        ROW_NUMBER() OVER (PARTITION BY [UserId], [Sembol] ORDER BY [Id]) AS [RowNumber]
                    FROM [KullaniciPortfoy]
                )
                DELETE FROM [KullaniciPortfoy]
                WHERE [Id] IN (
                    SELECT [Id]
                    FROM [DuplicatePositions]
                    WHERE [RowNumber] > 1
                );
                """);

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciPortfoy_UserId_Sembol",
                table: "KullaniciPortfoy",
                columns: new[] { "UserId", "Sembol" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KullaniciCuzdan");

            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [name] = N'IX_KullaniciPortfoy_UserId_Sembol'
                      AND [object_id] = OBJECT_ID(N'[KullaniciPortfoy]')
                )
                BEGIN
                    DROP INDEX [IX_KullaniciPortfoy_UserId_Sembol] ON [KullaniciPortfoy];
                END
                """);

            migrationBuilder.DropColumn(
                name: "GerceklesenKarZarar",
                table: "IslemGecmisi");

            migrationBuilder.AlterColumn<decimal>(
                name: "OrtalamaMaliyet",
                table: "KullaniciPortfoy",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,6)",
                oldPrecision: 18,
                oldScale: 6);

            migrationBuilder.AlterColumn<decimal>(
                name: "Fiyat",
                table: "IslemGecmisi",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.Sql("""
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE [name] = N'IX_KullaniciPortfoy_UserId'
                      AND [object_id] = OBJECT_ID(N'[KullaniciPortfoy]')
                )
                BEGIN
                    CREATE INDEX [IX_KullaniciPortfoy_UserId] ON [KullaniciPortfoy] ([UserId]);
                END
                """);
        }
    }
}
