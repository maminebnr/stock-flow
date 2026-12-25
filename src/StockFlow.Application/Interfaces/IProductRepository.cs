using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query, CancellationToken ct); // nouveau
    Task<Product?> GetDetailsAsync(int id, CancellationToken ct);
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);
    Task<List<Product>> GetLowStockAsync(CancellationToken ct);
    Task<bool> SkuExistsAsync(string sku, CancellationToken ct);
    Task<bool> ExistsAsync(int productId,CancellationToken ct);
    Task<List<StockMovement>> GetMovementsAsync(int productId, CancellationToken ct);
    void Add(Product product);
    void Remove(Product product);
}