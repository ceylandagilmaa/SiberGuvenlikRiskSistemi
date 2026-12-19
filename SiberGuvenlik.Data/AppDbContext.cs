using Microsoft.EntityFrameworkCore;
using SiberGuvenlik.Core.Entities;

namespace SiberGuvenlik.Data;

/// <summary>
/// Entity Framework Core (SQLite) veritabanı bağlamı.
/// </summary>
public class AppDbContext : DbContext
{
    public string VeritabaniYolu { get; }

    public DbSet<Varlik> Varliklar => Set<Varlik>();
    public DbSet<RiskKategorisi> RiskKategorileri => Set<RiskKategorisi>();
    public DbSet<RiskKaydi> RiskKayitlari => Set<RiskKaydi>();
    public DbSet<AnalizGecmisi> AnalizGecmisleri => Set<AnalizGecmisi>();
    public DbSet<FarkindalikTestSonucu> FarkindalikTestSonuclari => Set<FarkindalikTestSonucu>();

    public AppDbContext()
    {
        VeritabaniYolu = Path.Combine(AppContext.BaseDirectory, "siber_guvenlik.db");
    }

    public AppDbContext(string veritabaniYolu)
    {
        VeritabaniYolu = veritabaniYolu;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite($"Data Source={VeritabaniYolu}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Varlik>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Ad).IsRequired().HasMaxLength(120);
            entity.Property(v => v.Sahip).HasMaxLength(100);
            entity.Property(v => v.Aciklama).HasMaxLength(400);
        });

        modelBuilder.Entity<RiskKategorisi>(entity =>
        {
            entity.HasKey(k => k.Id);
            entity.Property(k => k.Ad).IsRequired().HasMaxLength(100);
            entity.Property(k => k.Aciklama).HasMaxLength(300);
        });

        modelBuilder.Entity<RiskKaydi>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Baslik).IsRequired().HasMaxLength(150);
            entity.Property(r => r.Aciklama).HasMaxLength(1000);
            entity.Property(r => r.CozumOnerisi).HasMaxLength(1000);

            entity.HasOne(r => r.Varlik)
                .WithMany(v => v.RiskKayitlari)
                .HasForeignKey(r => r.VarlikId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.RiskKategorisi)
                .WithMany(k => k.RiskKayitlari)
                .HasForeignKey(r => r.RiskKategorisiId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AnalizGecmisi>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.OzetGirdi).HasMaxLength(250);
            entity.Property(a => a.Bulgular).HasMaxLength(1500);

            entity.HasOne(a => a.Varlik)
                .WithMany(v => v.AnalizGecmisleri)
                .HasForeignKey(a => a.VarlikId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FarkindalikTestSonucu>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.Property(f => f.KatilimciAdi).IsRequired().HasMaxLength(100);
            entity.Property(f => f.SeviyeRozeti).HasMaxLength(80);
        });
    }
}
