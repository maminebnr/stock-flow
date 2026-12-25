using StockFlow.Application.Dtos;

namespace StockFlow.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query, CancellationToken ct); // nouveau
    Task<List<ProductReadDto>> GetAllAsync(CancellationToken ct);
    Task<ProductDetailsDto> GetDetailsAsync(int id, CancellationToken ct);
    Task<List<ProductReadDto>> GetLowStockAsync(CancellationToken ct);
    Task<ProductReadDto> CreateAsync(ProductCreateDto dto, CancellationToken ct);
    Task UpdateAsync(int id, ProductUpdateDto dto, CancellationToken ct);
    Task<int> RecordMovementAsync(int productId, MovementCreateDto dto, int? userId, CancellationToken ct);
    Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(int productId, CancellationToken ct);
}