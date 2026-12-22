using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;
namespace StockFlow.Api.Data.Configurations;

public class ProductSupplierConfiguration : IEntityTypeConfiguration<ProductSupplier>
{
    public void Configure(EntityTypeBuilder<ProductSupplier> e)
    {
        e.HasKey(ps => new { ps.ProductId, ps.SupplierId });
        e.Property(ps => ps.UnitCost).HasPrecision(18, 2);
    }
}