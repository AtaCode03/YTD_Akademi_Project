using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class AddUserStockPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KullaniciHisseTercihleri",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sembol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsWatched = table.Column<bool>(type: "bit", nullable: false),
                    AlertPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciHisseTercihleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KullaniciHisseTercihleri_KullaniciGiris_UserId",
                        column: x => x.UserId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciHisseTercihleri_UserId_Sembol",
                table: "KullaniciHisseTercihleri",
                columns: new[] { "UserId", "Sembol" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KullaniciHisseTercihleri");
        }
    }
}
