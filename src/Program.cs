using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using YTDAkademi.Data;
using YTDAkademi.Models;
using YTDAkademi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>(optional: true);
}

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddControllersWithViews();
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

// Register SQL Server Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationConnection")));

// Email Configuration
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPasswordHasher<KullaniciGiris>, PasswordHasher<KullaniciGiris>>();
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddScoped<IHistoricalMarketDataService, HistoricalMarketDataService>();
builder.Services.AddScoped<INewsAnalysisService, NewsAnalysisService>();
builder.Services.Configure<HashidOptions>(builder.Configuration.GetSection(HashidOptions.SectionName));
builder.Services.AddSingleton<IHashidService, HashidService>();
builder.Services.AddScoped<IPiyasaServisi, PiyasaServisi>();
builder.Services.AddScoped<IPortfoyServisi, PortfoyServisi>();
builder.Services.AddScoped<ITradingService, TradingService>();
builder.Services.AddHttpClient<IBistStockDataProvider, YahooFinanceBistStockDataProvider>(client =>
{
    client.BaseAddress = new Uri("https://query1.finance.yahoo.com/");
    client.Timeout = TimeSpan.FromSeconds(20);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 YTDAkademi/1.0");
    client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
});
builder.Services.AddSingleton<IBistStockPriceService, BistStockPriceService>();


var googleOAuthSettings = GoogleOAuthSettings.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton(googleOAuthSettings);

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "YTDAkademi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "YTDAkademi_Users";
var jwtExpireMinutes = int.TryParse(builder.Configuration["Jwt:ExpireMinutes"], out var expireMinutes) && expireMinutes > 0
    ? expireMinutes
    : 60;
var configuredJwtKey = builder.Configuration["Jwt:Key"];
var jwtKey = string.IsNullOrWhiteSpace(configuredJwtKey)
    ? Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
    : configuredJwtKey;

builder.Services.Configure<JwtOptions>(options =>
{
    options.Key = jwtKey;
    options.Issuer = jwtIssuer;
    options.Audience = jwtAudience;
    options.ExpireMinutes = jwtExpireMinutes;
});
builder.Services.AddScoped<IJwtService, JwtService>();

// Authentication Configuration
var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
});

authBuilder.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/Home/Index";
    options.LogoutPath = "/Home/Index";
    options.ExpireTimeSpan = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
});

authBuilder.AddCookie(AuthSchemes.GoogleExternal, options =>
{
    options.Cookie.Name = "YTDA.GoogleExternal";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(5);
});

if (googleOAuthSettings.IsConfigured)
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleOAuthSettings.ClientId;
        options.ClientSecret = googleOAuthSettings.ClientSecret;
        options.CallbackPath = googleOAuthSettings.RemoteCallbackPath;
        options.SignInScheme = AuthSchemes.GoogleExternal;
        options.SaveTokens = false;
        options.Scope.Clear();
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Events.OnRemoteFailure = context =>
        {
            context.HandleResponse();
            context.Response.Redirect("/Home/Login?googleError=oauth_failed");
            return Task.CompletedTask;
        };
    });
}

authBuilder.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Piyasa Verisi Arka Plan Servisi (BackgroundService)
builder.Services.AddHostedService<Bist100HistoricalDataHostedService>();
builder.Services.AddHostedService<PiyasaVeriGuncelleyici>();
builder.Services.AddHostedService<BistStockPriceRefreshHostedService>();
builder.Services.AddHostedService<EmirGerceklestirmeServisi>();

// Haber Akışı Arka Plan Servisi
builder.Services.AddHostedService<HaberGuncelleyici>();

// AI Servisini Singleton olarak ekleyelim
builder.Services.AddSingleton<PiyasaDuyarliligiAIServisi>();



var app = builder.Build();

// Apply EF Core migrations at startup so the database schema has a single source of truth.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        context.Database.Migrate();
        await BistStockSeedService.SeedAsync(context);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Veritabani migration'lari uygulanamadi.");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
