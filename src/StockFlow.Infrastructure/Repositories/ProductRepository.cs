using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;
namespace StockFlow.Infrastructure.Repositories;


public class ProductRepository(AppDbContext db) : IProductRepository
{
    /*public Task<List<Product>> GetAllAsync1(CancellationToken ct)
    => db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);*/

    public Task<List<Product>> GetAllAsync(CancellationToken ct)
    => db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
    public Task<Product?> GetDetailsAsync(int id, CancellationToken ct)
    => db.Products.AsNoTracking()
    .Include(p => p.Category)
    .Include(p => p.ProductSuppliers).ThenInclude(ps => ps.Supplier)
    .AsSplitQuery()
    .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct)
    => db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<Product>> GetLowStockAsync(CancellationToken ct)
    => db.Products.AsNoTracking()
    .Where(p => p.IsActive && p.Quantity <= p.ReorderLevel)
    .OrderBy(p => p.Quantity).ToListAsync(ct);

    public Task<bool> SkuExistsAsync(string sku, CancellationToken ct)
    => db.Products.AsNoTracking().AnyAsync(p => p.Sku == sku, ct);

    public Task<List<StockMovement>> GetMovementsAsync(int productId, CancellationToken ct)
    => db.Products.AsNoTracking()
        .Where(p => p.Id == productId)
        .SelectMany(p => p.Movements)
        .OrderByDescending(m => m.Date)
        .ToListAsync(ct);

    public void Add(Product product)
    => db.Products.Add(product);

    public Task<bool> ExistsAsync(int productId, CancellationToken ct)

    => db.Products.AsNoTracking().AnyAsync(p => p.Id == productId, ct);

    public async Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query, CancellationToken ct)
    {
        // Rien n'est exécuté ici : on construit la requête
        var q = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(p => p.Name.Contains(query.Search) || p.Sku == query.Search);
        if (query.CategoryId is int categoryId)
            q = q.Where(p => p.CategoryId == categoryId);
        if (query.ActiveOnly)
            q = q.Where(p => p.IsActive);
        var total = await q.CountAsync(ct); // SELECT COUNT(*)
        var items = await ApplySorting(q, query.Sort)
        .Skip((query.Page - 1) * query.PageSize) // OFFSET
        .Take(query.PageSize) // FETCH NEXT
        .Select(p => new ProductReadDto(p.Id, p.Sku, p.Name, p.Price, p.Quantity,
        p.ReorderLevel, p.IsActive, p.Quantity <= p.ReorderLevel))
        .ToListAsync(ct); // exécution
        return new PagedResult<ProductReadDto>(items, query.Page, query.PageSize, total);
    }

    // Liste blanche : le client choisit parmi ces champs, jamais un nom de colonne libre.
    // Le tri secondaire par Id rend l'ordre stable d'une page à l'autre.
    private static IQueryable<Product> ApplySorting(IQueryable<Product> q, string? sort)
    => sort?.ToLowerInvariant() switch
    {
        "name" => q.OrderBy(p => p.Name).ThenBy(p => p.Id),
        "-name" => q.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
        "price" => q.OrderBy(p => p.Price).ThenBy(p => p.Id),
        "-price" => q.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
        "quantity" => q.OrderBy(p => p.Quantity).ThenBy(p => p.Id),
        "-quantity" => q.OrderByDescending(p => p.Quantity).ThenBy(p => p.Id),
        _ => q.OrderBy(p => p.Id)
    };
    public void Remove(Product product) => db.Products.Remove(product);
}

