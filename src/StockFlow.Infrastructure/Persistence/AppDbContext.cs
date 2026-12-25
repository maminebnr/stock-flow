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
            e.Property(p => p.Price).HasPrecision(18, 2);
          e.Property(p => p.Barcode).HasMaxLength(50);

            e.HasIndex(p => p.Name); // nouveau : tri par nom
            e.HasIndex(p => p.Price); // nouveau : tri par prix
            
            e.HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            var seed = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            e.HasData(
            new
            {
                Id = 1,
                Sku = "PRD-001",
                Name = "Clavier mécanique",
                Price = 189.90m,
                Quantity = 25,
                ReorderLevel = 5,
                Barcode="BRC001",
                IsActive = true,
                CreatedAt = seed,
                CategoryId = 1
            },
            new
            {
                Id = 2,
                Sku = "PRD-002",
                Name = "Souris sans fil",
                Price = 59.00m,
                Quantity = 3,
                ReorderLevel = 5,
                Barcode="BRC002",
                IsActive = true,
                CreatedAt = seed,
                CategoryId = 1
            },
            new
            {
                Id = 3,
                Sku = "PRD-003",
                Name = "Écran 27 pouces",
                Price = 899.00m,
                Quantity = 8,
                ReorderLevel = 5,
                Barcode="BRC003",
                IsActive = true,
                CreatedAt = seed,
                CategoryId = 2
            });

        });
        mb.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(c => c.Name).IsUnique();
        });
    }
}