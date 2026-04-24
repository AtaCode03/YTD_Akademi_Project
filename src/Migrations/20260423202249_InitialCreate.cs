using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YTDAkademi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AIDuyarlilik",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vakit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HaberPuani = table.Column<float>(type: "real", nullable: false),
                    EndeksDegisimi = table.Column<float>(type: "real", nullable: false),
                    TahminEdilenDurum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AIOzet = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIDuyarlilik", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EgitimDersleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KapakGorseliUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EgitimDersleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KullaniciGiris",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordSalt = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AuthProvider = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExternalId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false),
                    EmailVerificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailVerificationExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KvkkAcceptedVersion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    KvkkAcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DisclaimerAcceptedVersion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DisclaimerAcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciGiris", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MarketMovers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sembol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    YuzdelikDegisim = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    MiktarDegisim = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    IsGainer = table.Column<bool>(type: "bit", nullable: false),
                    Sira = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketMovers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PiyasaHaberleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Ozet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kaynak = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    YayinTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PiyasaHaberleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PiyasaOzetleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Sembol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    YuzdelikDegisim = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    MiktarDegisim = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Trend = table.Column<int>(type: "int", nullable: false),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PiyasaOzetleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IslemGecmisi",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sembol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IslemTipi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemGecmisi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IslemGecmisi_KullaniciGiris_UserId",
                        column: x => x.UserId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KullaniciBilgileri",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SimulationBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalTradesCount = table.Column<int>(type: "int", nullable: false),
                    RiskProfileScore = table.Column<int>(type: "int", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: true),
                    EducationLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AboutMe = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciBilgileri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KullaniciBilgileri_KullaniciGiris_UserId",
                        column: x => x.UserId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KullaniciPortfoy",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sembol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false),
                    OrtalamaMaliyet = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KullaniciPortfoy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KullaniciPortfoy_KullaniciGiris_UserId",
                        column: x => x.UserId,
                        principalTable: "KullaniciGiris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IslemGecmisi_UserId",
                table: "IslemGecmisi",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciBilgileri_UserId",
                table: "KullaniciBilgileri",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciGiris_Email",
                table: "KullaniciGiris",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KullaniciPortfoy_UserId",
                table: "KullaniciPortfoy",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIDuyarlilik");

            migrationBuilder.DropTable(
                name: "EgitimDersleri");

            migrationBuilder.DropTable(
                name: "IslemGecmisi");

            migrationBuilder.DropTable(
                name: "KullaniciBilgileri");

            migrationBuilder.DropTable(
                name: "KullaniciPortfoy");

            migrationBuilder.DropTable(
                name: "MarketMovers");

            migrationBuilder.DropTable(
                name: "PiyasaHaberleri");

            migrationBuilder.DropTable(
                name: "PiyasaOzetleri");

            migrationBuilder.DropTable(
                name: "KullaniciGiris");
        }
    }
}
