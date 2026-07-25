using Khata.Api.Domain.Entities;
using Khata.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Khata.Api.Infrastructure.PersistentAdapters.PostgreSQL;

public class KhataDbContext : DbContext
{
    public KhataDbContext(DbContextOptions<KhataDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<OtpChallenge> OtpChallenges => Set<OtpChallenge>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<KhataEntity> Entities => Set<KhataEntity>();
    public DbSet<Party> Parties => Set<Party>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Seller> Sellers => Set<Seller>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<SyncCounter> SyncCounters => Set<SyncCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.PhoneNumber).IsUnique();
            entity.Property(x => x.DisplayName).HasMaxLength(200);
        });

        modelBuilder.Entity<OtpChallenge>(entity =>
        {
            entity.ToTable("otp_challenges");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
            entity.Property(x => x.OtpHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.PhoneNumber);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.TokenHash).IsUnique();
            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<KhataEntity>(entity =>
        {
            entity.ToTable("entities");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.BusinessCategory).HasMaxLength(100);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(x => x.EntityType).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => x.UserId);
            entity.HasIndex(x => x.SyncVersion);
        });

        modelBuilder.Entity<Party>(entity =>
        {
            entity.ToTable("parties");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(20);
            entity.Property(x => x.Notes).HasMaxLength(1000);
            entity.Property(x => x.Balance).HasPrecision(18, 2);
            entity.Property(x => x.PartyType).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => x.EntityId);
            entity.HasIndex(x => x.SyncVersion);
        });

        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.ToTable("ledger_entries");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Note).HasMaxLength(1000);
            entity.Property(x => x.EntryType).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => new { x.EntityId, x.PartyId });
            entity.HasIndex(x => x.SyncVersion);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Sku).HasMaxLength(64);
            entity.Property(x => x.Unit).HasMaxLength(32).IsRequired();
            entity.Property(x => x.SalePrice).HasPrecision(18, 2);
            entity.Property(x => x.PurchasePrice).HasPrecision(18, 2);
            entity.Property(x => x.StockQuantity).HasPrecision(18, 3);
            entity.Property(x => x.LowStockThreshold).HasPrecision(18, 3);
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => x.EntityId);
            entity.HasIndex(x => x.SyncVersion);
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.ToTable("sellers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(20);
            entity.Property(x => x.Role).HasMaxLength(64).IsRequired();
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => x.EntityId);
            entity.HasIndex(x => x.SyncVersion);
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.ToTable("stock_movements");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Quantity).HasPrecision(18, 3);
            entity.Property(x => x.Note).HasMaxLength(1000);
            entity.Property(x => x.MovementType).HasConversion<string>().HasMaxLength(32);
            entity.HasIndex(x => x.ClientId);
            entity.HasIndex(x => new { x.EntityId, x.ProductId });
            entity.HasIndex(x => x.SyncVersion);
        });

        modelBuilder.Entity<SyncCounter>(entity =>
        {
            entity.ToTable("sync_counters");
            entity.HasKey(x => x.Id);
            entity.HasData(new SyncCounter { Id = 1, Value = 0 });
        });

        base.OnModelCreating(modelBuilder);
    }
}
