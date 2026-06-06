using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class AddBekleyenEmir : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BekleyenEmir",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sembol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IslemTipi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    TahminiFiyat = table.Column<decimal>(type: "decimal(18, 2)", nullable: false),
                    BlokeTutar = table.Column<decimal>(type: "decimal(18, 2)", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EmirTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BekleyenEmir", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BekleyenEmir_KullaniciGiris_UserId",
                        column: x => x.UserId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BekleyenEmir_Durum_EmirTarihi",
                table: "BekleyenEmir",
                columns: new[] { "Durum", "EmirTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_BekleyenEmir_UserId_Durum",
                table: "BekleyenEmir",
                columns: new[] { "UserId", "Durum" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BekleyenEmir");
        }
    }
}
