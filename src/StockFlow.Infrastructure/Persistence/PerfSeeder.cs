using Microsoft.Extensions.DependencyInjection;
using StockFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace StockFlow.Infrastructure.Persistence;

public static class PerfSeeder
{
    private const int Batches = 50;
    private const int BatchSize = 1000;
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Products.AnyAsync(p => p.Sku.StartsWith("PERF-"), ct))
        {
            Console.WriteLine("Données de performance déjà présentes");
            return;
        }
        var categoryIds = await db.Categories.Select(c => c.Id).ToListAsync(ct);
        var random = new Random(42); // mêmes données à chaque fois
        for (var batch = 0; batch < Batches; batch++)
        {
            for (var i = 0; i < BatchSize; i++)
            {
                db.Products.Add(Product.Create(
                sku: $"PERF-{batch:D2}-{i:D4}",
                name: $"Produit {batch * BatchSize + i}",
                description: "Produit généré pour les tests de performance",
                price: random.Next(100, 50_000) / 100m,
                initialQuantity: random.Next(0, 200),
                reorderLevel: 5,
                categoryId: categoryIds[random.Next(categoryIds.Count)]));
            }
            await db.SaveChangesAsync(ct);
            db.ChangeTracker.Clear(); // sinon 50 000 entités suivies
            Console.WriteLine($"{(batch + 1) * BatchSize} produits");
        }
    }
}