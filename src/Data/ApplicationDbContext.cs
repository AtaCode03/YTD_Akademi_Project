using Microsoft.EntityFrameworkCore;
using YTDAkademi.Models;

namespace YTDAkademi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<KullaniciGiris> Kullanicilar { get; set; }
        public DbSet<KullaniciBilgileri> Profiller { get; set; }
        public DbSet<KullaniciCuzdan> KullaniciCuzdanlar { get; set; }
        public DbSet<EgitimDers> EgitimDersleri { get; set; }
        public DbSet<KullaniciPortfoy> Portfoyler { get; set; }
        public DbSet<IslemGecmisi> IslemGecmisleri { get; set; }
        public DbSet<BekleyenEmir> BekleyenEmirler { get; set; }
        public DbSet<PiyasaOzeti> PiyasaOzetleri { get; set; }
        public DbSet<PiyasaHaberi> PiyasaHaberleri { get; set; }
        public DbSet<MarketMover> MarketMovers { get; set; }
        public DbSet<AIDuyarlilik> AIDuyarlilikler { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<Bist100HistoricalPrice> Bist100HistoricalPrices { get; set; }
        public DbSet<HaberAnalizi> HaberAnalizleri { get; set; }
        public DbSet<KullaniciHisseTercihi> HisseTercihleri { get; set; }
        public DbSet<BistStock> BistStocks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Portföy ve İşlem Geçmişi İlişkileri
            modelBuilder.Entity<KullaniciCuzdan>()
                .HasOne(c => c.Kullanici)
                .WithOne(u => u.Cuzdan)
                .HasForeignKey<KullaniciCuzdan>(c => c.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<KullaniciCuzdan>()
                .Property(c => c.CashBalance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<KullaniciPortfoy>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<KullaniciPortfoy>()
                .HasIndex(p => new { p.UserId, p.Sembol })
                .IsUnique();

            modelBuilder.Entity<KullaniciPortfoy>()
                .Property(p => p.OrtalamaMaliyet)
                .HasPrecision(18, 6);

            modelBuilder.Entity<IslemGecmisi>()
                .HasOne(i => i.User)
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<IslemGecmisi>()
                .Property(i => i.Fiyat)
                .HasPrecision(18, 4);

            modelBuilder.Entity<IslemGecmisi>()
                .Property(i => i.ToplamTutar)
                .HasPrecision(18, 2);

            modelBuilder.Entity<IslemGecmisi>()
                .Property(i => i.GerceklesenKarZarar)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BekleyenEmir>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BekleyenEmir>()
                .HasIndex(e => new { e.Durum, e.EmirTarihi });

            modelBuilder.Entity<BekleyenEmir>()
                .HasIndex(e => new { e.UserId, e.Durum });

            modelBuilder.Entity<KullaniciHisseTercihi>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<KullaniciHisseTercihi>()
                .HasIndex(t => new { t.UserId, t.Sembol })
                .IsUnique();

            modelBuilder.Entity<BistStock>()
                .HasIndex(s => s.Symbol)
                .IsUnique();



            // Unique Email Index
            modelBuilder.Entity<KullaniciGiris>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<PiyasaOzeti>()
                .HasIndex(p => p.Sembol)
                .IsUnique();

            modelBuilder.Entity<PiyasaHaberi>()
                .HasIndex(h => h.Url)
                .IsUnique()
                .HasFilter("[Url] IS NOT NULL");

            modelBuilder.Entity<MarketMover>()
                .Property(m => m.SonGuncelleme)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<UserRefreshToken>()
                .HasIndex(t => t.TokenHash)
                .IsUnique();

            modelBuilder.Entity<UserRefreshToken>()
                .HasOne(t => t.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Bist100HistoricalPrice>()
                .HasIndex(p => p.Date)
                .IsUnique();

            modelBuilder.Entity<HaberAnalizi>()
                .HasIndex(a => a.PiyasaHaberiId)
                .IsUnique();

            modelBuilder.Entity<HaberAnalizi>()
                .HasOne(a => a.Haber)
                .WithOne(h => h.Analiz)
                .HasForeignKey<HaberAnalizi>(a => a.PiyasaHaberiId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-One Relationship Setup
            modelBuilder.Entity<KullaniciGiris>()
                .HasOne(g => g.Bilgileri)
                .WithOne(b => b.Giriş)
                .HasForeignKey<KullaniciBilgileri>(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
