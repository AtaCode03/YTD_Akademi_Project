using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class AddBistStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BistStocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SectorKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SectorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsBist30 = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BistStocks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BistStocks_Symbol",
                table: "BistStocks",
                column: "Symbol",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BistStocks");
        }
    }
}
