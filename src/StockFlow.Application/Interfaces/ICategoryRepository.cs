namespace StockFlow.Application.Interfaces;

public interface ICategoryRepository
{
    Task<bool> ExistsAsync(int id, CancellationToken ct);
}
