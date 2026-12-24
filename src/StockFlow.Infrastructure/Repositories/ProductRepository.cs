using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;


public class ProductRepository(AppDbContext db) : IProductRepository
{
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
    
}

