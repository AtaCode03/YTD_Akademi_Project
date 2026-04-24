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
        public DbSet<EgitimDers> EgitimDersleri { get; set; }
        public DbSet<KullaniciPortfoy> Portfoyler { get; set; }
        public DbSet<IslemGecmisi> IslemGecmisleri { get; set; }
        public DbSet<PiyasaOzeti> PiyasaOzetleri { get; set; }
        public DbSet<PiyasaHaberi> PiyasaHaberleri { get; set; }
        public DbSet<MarketMover> MarketMovers { get; set; }
        public DbSet<AIDuyarlilik> AIDuyarlilikler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Portföy ve İşlem Geçmişi İlişkileri
            modelBuilder.Entity<KullaniciPortfoy>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<IslemGecmisi>()
                .HasOne(i => i.User)
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique Email Index
            modelBuilder.Entity<KullaniciGiris>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // One-to-One Relationship Setup
            modelBuilder.Entity<KullaniciGiris>()
                .HasOne(g => g.Bilgileri)
                .WithOne(b => b.Giriş)
                .HasForeignKey<KullaniciBilgileri>(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
