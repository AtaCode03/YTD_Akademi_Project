using Microsoft.EntityFrameworkCore;
using YTDAkademi.Data;
using YTDAkademi.Models;
using YTDAkademi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews();

// Register SQL Server Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationConnection")));

// Email Configuration
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();

// JWT Configuration
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtService, JwtService>();

// Authentication Configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Cookies";
    options.DefaultChallengeScheme = "Google";
})
.AddCookie("Cookies", options =>
{
    options.LoginPath = "/Home/Index"; // Unauthenticated → Landing Page
    options.LogoutPath = "/Home/Index";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true; // Her istekte süre sıfırlanır
})
.AddGoogle("Google", options =>
{
    options.ClientId = builder.Configuration["Google:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["Google:ClientSecret"] ?? "";
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? ""))
    };
});

// Piyasa Verisi Arka Plan Servisi (BackgroundService)
builder.Services.AddHostedService<YTDAkademi.Services.PiyasaVeriGuncelleyici>();

// Ekonomik Takvim özelliği iptal edildi.
// Haber Akışı Arka Plan Servisi
builder.Services.AddHostedService<YTDAkademi.Services.HaberGuncelleyici>();

// AI Servisini Singleton olarak ekleyelim
builder.Services.AddSingleton<YTDAkademi.Services.PiyasaDuyarliligiAIServisi>();

var app = builder.Build();

// Ensure the database and tables are created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();

    // EnsureCreated() mevcut DB'de yeni tablo eklemez. Tabloları elle oluştur.
    try
    {
        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PiyasaOzetleri')
            BEGIN
                CREATE TABLE PiyasaOzetleri (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Sembol NVARCHAR(50) NOT NULL,
                    Baslik NVARCHAR(100) NOT NULL,
                    Fiyat DECIMAL(18,4) NOT NULL DEFAULT 0,
                    YuzdelikDegisim DECIMAL(8,2) NOT NULL DEFAULT 0,
                    MiktarDegisim DECIMAL(18,4) NOT NULL DEFAULT 0,
                    Trend INT NOT NULL DEFAULT 0,
                    SonGuncelleme DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                );
            END
        ");

        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EkonomikTakvimEtkinlikleri')
            BEGIN
                CREATE TABLE EkonomikTakvimEtkinlikleri (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Baslik NVARCHAR(300) NOT NULL,
                    Ulke NVARCHAR(10) NOT NULL DEFAULT 'TR',
                    ParaBirimi NVARCHAR(10) NULL,
                    Tarih DATETIME2 NOT NULL,
                    OnemDerecesi INT NOT NULL DEFAULT 2,
                    Beklenti NVARCHAR(100) NULL,
                    Onceki NVARCHAR(100) NULL,
                    Gerceklesen NVARCHAR(100) NULL,
                    Kategori NVARCHAR(50) NULL,
                    Degisim DECIMAL(18,6) NULL,
                    DegisimYuzde DECIMAL(18,6) NULL,
                    SonGuncelleme DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                );
            END
        ");

        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PiyasaHaberleri')
            BEGIN
                CREATE TABLE PiyasaHaberleri (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Baslik NVARCHAR(300) NOT NULL,
                    Ozet NVARCHAR(MAX) NULL,
                    Url NVARCHAR(MAX) NULL,
                    Kaynak NVARCHAR(100) NULL,
                    YayinTarihi DATETIME2 NOT NULL,
                    Kategori NVARCHAR(50) NULL,
                    SonGuncelleme DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                );
            END
        ");

        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MarketMovers')
            BEGIN
                CREATE TABLE MarketMovers (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Tarih DATETIME2 NOT NULL,
                    Sembol NVARCHAR(50) NOT NULL,
                    Baslik NVARCHAR(100) NOT NULL,
                    Fiyat DECIMAL(18,4) NOT NULL,
                    YuzdelikDegisim DECIMAL(8,2) NOT NULL,
                    MiktarDegisim DECIMAL(18,4) NOT NULL,
                    IsGainer BIT NOT NULL,
                    Sira INT NOT NULL
                );
            END
        ");

        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AIDuyarlilik')
            BEGIN
                CREATE TABLE AIDuyarlilik (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Tarih DATETIME2 NOT NULL,
                    Vakit NVARCHAR(20) NOT NULL,
                    HaberPuani REAL NOT NULL,
                    EndeksDegisimi REAL NOT NULL,
                    TahminEdilenDurum NVARCHAR(50) NOT NULL,
                    AIOzet NVARCHAR(MAX) NOT NULL
                );
            END
        ");
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Tablo kontrolleri sırasında hata oluştu.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
