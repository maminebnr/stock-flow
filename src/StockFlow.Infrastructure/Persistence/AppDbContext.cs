using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
namespace StockFlow.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
: DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        mb.Entity<Product>(e =>
        {
            e.Property(p => p.Sku).HasMaxLength(20).IsRequired();
            e.HasIndex(p => p.Sku).IsUnique();
            e.Property(p => p.Name).HasMaxLength(100).IsRequired();
            e.Property(p => p.Description).HasMaxLength(500);
            e.Property(p => p.Barcode).HasMaxLength(50);
            e.Property(p => p.Price).HasPrecision(18, 2);
            e.Property(p => p.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            e.HasData(
            new Product
            {
                Id = 1,
                Sku = "PRD-001",
                CategoryId = 1,
                Name = "Clavier mécanique",
                Price = 189.90m,
                Quantity = 25,
                Barcode = "BCD-001",
                CreatedAt = seedDate
            },
            new Product
            {
                Id = 2,
                Sku = "PRD-002",
                CategoryId = 1,
                Name = "Souris sans fil",
                Price = 59.00m,
                Quantity = 3,
                Barcode = "BCD-002",
                CreatedAt = seedDate
            },
            new Product
            {
                Id = 3,
                Sku = "PRD-003",
                CategoryId = 2,
                Name = "Écran 27 pouces",
                Price = 899.00m,
                Quantity = 8,
                Barcode = "BCD-003",
                CreatedAt = seedDate
            });
        });
        mb.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(c => c.Name).IsUnique();
        });
    }
}