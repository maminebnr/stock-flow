
using AutoMapper;
using Microsoft.Extensions.Logging;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Application.Services;
public class StockService(IProductRepository products, IUnitOfWork uow, IMapper mapper,
ILogger<StockService> logger) : IStockService // nouveau
{
    public async Task<MovementResultDto> RecordMovementAsync(int productId,
    MovementCreateDto dto, int? userId, CancellationToken ct)
    {
        var product = await products.GetByIdAsync(productId, ct)
        ?? throw new NotFoundException("Produit", productId);
        product.ApplyMovement(dto.Type, dto.Quantity, dto.Reason, userId);
        await uow.SaveChangesAsync(ct);
        // Après SaveChanges : on ne raconte que ce qui a vraiment eu lieu
        logger.LogInformation(
        "Mouvement {Type} de {Quantity} sur {Sku} par l'utilisateur {UserId}, stock : {NewQuantity}",
        dto.Type, dto.Quantity, product.Sku, userId, product.Quantity);
        if (product.Quantity == 0)
            logger.LogWarning("Stock bas pour {Sku} : {Quantity} (seuil {ReorderLevel})",
            product.Sku, product.Quantity, product.ReorderLevel);
        return new MovementResultDto(product.Quantity);
    }
    public async Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(int productId,
    CancellationToken ct)
    {
        if (!await products.ExistsAsync(productId, ct))
            throw new NotFoundException("Produit", productId);
        return mapper.Map<List<MovementReadDto>>(await products.GetMovementsAsync(productId, ct));
    }
}