using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;

public interface ICategoryRepository
{
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<List<Category>> GetAllAsync(CancellationToken ct);
    Task<Category?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct);
    Task<bool> HasProductsAsync(int id, CancellationToken ct);
    void Add(Category category);
    void Remove(Category category);
}
