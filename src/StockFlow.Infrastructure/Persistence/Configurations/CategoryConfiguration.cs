using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Api.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> e)
    {
        e.Property(c => c.Name)
            .HasMaxLength(50);

        e.HasIndex(c => c.Name)
            .IsUnique();

        e.HasData(
            new Category { Id = 1, Name = "Périphériques" },
            new Category { Id = 2, Name = "Écrans" },
            new Category { Id = 3, Name = "Réseau" }
        );
    }
}