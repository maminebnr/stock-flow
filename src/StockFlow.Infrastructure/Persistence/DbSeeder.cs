using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
namespace StockFlow.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Admin)) return;
        var password = config["Seed:AdminPassword"]
        ?? throw new InvalidOperationException(
        "Seed:AdminPassword manquant : dotnet user-secrets set \"Seed:AdminPassword\" \"...\"");
        var admin = User.Create("admin@stockflow.tn", "Administrateur StockFlow", UserRole.Admin);
        admin.SetPasswordHash(passwords.Hash(admin, password));
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}