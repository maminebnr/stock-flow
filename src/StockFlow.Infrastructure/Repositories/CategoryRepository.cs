using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Infrastructure.Persistence;

public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<bool> ExistsAsync(int id, CancellationToken ct)
    => db.Categories.AsNoTracking().AnyAsync(c => c.Id == id, ct);
}
