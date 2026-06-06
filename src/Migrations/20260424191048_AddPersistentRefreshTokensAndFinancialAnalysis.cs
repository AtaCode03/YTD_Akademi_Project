using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class AddPersistentRefreshTokensAndFinancialAnalysis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GuvenSkoru",
                table: "AIDuyarlilik",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "HaberEtkisi",
                table: "AIDuyarlilik",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "HasEnoughData",
                table: "AIDuyarlilik",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RiskFaktorleri",
                table: "AIDuyarlilik",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TeknikAnalizOzeti",
                table: "AIDuyarlilik",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "YatirimKarari",
                table: "AIDuyarlilik",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Bist100HistoricalPrices",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Open = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Close = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    High = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Low = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Volume = table.Column<long>(type: "bigint", nullable: false),
                    DailyReturnPercent = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    VolatilityPercent = table.Column<decimal>(type: "decimal(9,4)", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bist100HistoricalPrices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HaberAnalizleri",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PiyasaHaberiId = table.Column<int>(type: "int", nullable: false),
                    Sentiment = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SentimentScore = table.Column<decimal>(type: "decimal(5,4)", nullable: false),
                    OnemDerecesi = table.Column<int>(type: "int", nullable: false),
                    IsManipulative = table.Column<bool>(type: "bit", nullable: false),
                    IsLowQuality = table.Column<bool>(type: "bit", nullable: false),
                    FilterReason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    AnalyzedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HaberAnalizleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HaberAnalizleri_PiyasaHaberleri_PiyasaHaberiId",
                        column: x => x.PiyasaHaberiId,
                        principalTable: "PiyasaHaberleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRefreshTokens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ReuseDetectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedByIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    RevokedByIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRefreshTokens_KullaniciGiris_UserId",
                        column: x => x.UserId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bist100HistoricalPrices_Date",
                table: "Bist100HistoricalPrices",
                column: "Date",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HaberAnalizleri_PiyasaHaberiId",
                table: "HaberAnalizleri",
                column: "PiyasaHaberiId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRefreshTokens_TokenHash",
                table: "UserRefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRefreshTokens_UserId",
                table: "UserRefreshTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bist100HistoricalPrices");

            migrationBuilder.DropTable(
                name: "HaberAnalizleri");

            migrationBuilder.DropTable(
                name: "UserRefreshTokens");

            migrationBuilder.DropColumn(
                name: "GuvenSkoru",
                table: "AIDuyarlilik");

            migrationBuilder.DropColumn(
                name: "HaberEtkisi",
                table: "AIDuyarlilik");

            migrationBuilder.DropColumn(
                name: "HasEnoughData",
                table: "AIDuyarlilik");

            migrationBuilder.DropColumn(
                name: "RiskFaktorleri",
                table: "AIDuyarlilik");

            migrationBuilder.DropColumn(
                name: "TeknikAnalizOzeti",
                table: "AIDuyarlilik");

            migrationBuilder.DropColumn(
                name: "YatirimKarari",
                table: "AIDuyarlilik");
        }
    }
}
