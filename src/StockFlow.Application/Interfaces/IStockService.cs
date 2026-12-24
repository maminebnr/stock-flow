
using StockFlow.Application.Dtos;

namespace StockFlow.Application.Interfaces;

public interface IStockService
{
    Task<MovementResultDto> RecordMovementAsync(int productId, MovementCreateDto dto,
    int? userId, CancellationToken ct);
    Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(int productId, CancellationToken ct);
}