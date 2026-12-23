using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Domain.Entities;

namespace StockFlow.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> e)
    {
        e.Property(u => u.Email).HasMaxLength(150).IsRequired();
        e.HasIndex(u => u.Email).IsUnique();
        e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
        e.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
        e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
        e.HasMany(u => u.RefreshTokens).WithOne(t => t.User)
        .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> e)
    {
        e.Property(t => t.TokenHash).HasMaxLength(64).IsRequired(); // SHA-256 en hexadécimal
        e.HasIndex(t => t.TokenHash).IsUnique();
    }
}