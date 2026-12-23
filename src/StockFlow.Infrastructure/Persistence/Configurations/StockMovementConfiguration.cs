using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Api.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> e)
    {
        e.Property(m => m.Type).HasConversion<string>().HasMaxLength(10);
        e.HasIndex(m => new { m.ProductId, m.Date });
        e.HasOne(m => m.Product).WithMany(p => p.Movements)
        .HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne(m => m.User).WithMany()
        .HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

