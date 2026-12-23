using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;

public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<bool> ExistsAsync(int id, CancellationToken ct)
    => db.Categories.AsNoTracking().AnyAsync(c => c.Id == id, ct);

    public Task<List<Category>> GetAllAsync(CancellationToken ct)
    => db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public Task<Category?> GetByIdAsync(int id, CancellationToken ct)
    => db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> NameExistsAsync(string name, int? exceptId, CancellationToken ct)
    => db.Categories.AsNoTracking()
        .AnyAsync(c => c.Name == name && (!exceptId.HasValue || c.Id != exceptId.Value), ct);

    public Task<bool> HasProductsAsync(int id, CancellationToken ct)
    => db.Products.AsNoTracking().AnyAsync(p => p.CategoryId == id, ct);

    public void Add(Category category)
    => db.Categories.Add(category);

    public void Remove(Category category)
    => db.Categories.Remove(category);
}
