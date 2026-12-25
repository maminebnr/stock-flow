using AutoMapper;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Services;

public class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    IUnitOfWork uow,
    IMapper mapper) : IProductService
{
    /*public async Task<List<ProductReadDto>> GetAllAsync(CancellationToken ct)
        => mapper.Map<List<ProductReadDto>>(await products.GetAllAsync(ct));*/

    public Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query, CancellationToken ct)
=> products.GetPagedAsync(query, ct);

    public async Task<ProductDetailsDto> GetDetailsAsync(int id, CancellationToken ct)
    {
        var p = await products.GetDetailsAsync(id, ct)
            ?? throw new NotFoundException("Produit", id);
        return mapper.Map<ProductDetailsDto>(p);
    }

    public async Task<List<ProductReadDto>> GetLowStockAsync(CancellationToken ct)
        => mapper.Map<List<ProductReadDto>>(await products.GetLowStockAsync(ct));

    public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto, CancellationToken ct)
    {
        if (await products.SkuExistsAsync(dto.Sku, ct))
            throw new ConflictException($"Le SKU {dto.Sku} existe déjà");
        if (!await categories.ExistsAsync(dto.CategoryId, ct))
            throw new NotFoundException("Catégorie", dto.CategoryId);

        var product = mapper.Map<Product>(dto);
        products.Add(product);
        await uow.SaveChangesAsync(ct);
        return mapper.Map<ProductReadDto>(product);
    }

    public async Task UpdateAsync(int id, ProductUpdateDto dto, CancellationToken ct)
    {
        var p = await products.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Produit", id);
        mapper.Map(dto, p);                 // copie Name, Price, ReorderLevel, IsActive dans l'entité suivie
        p.UpdatedAt = DateTime.UtcNow;
        await uow.SaveChangesAsync(ct);
    }

    public async Task<int> RecordMovementAsync(int productId,
        MovementCreateDto dto, int? userId, CancellationToken ct)
    {
        var p = await products.GetByIdAsync(productId, ct)
            ?? throw new NotFoundException("Produit", productId);
        p.ApplyMovement(dto.Type, dto.Quantity, dto.Reason, userId);
        await uow.SaveChangesAsync(ct);
        return p.Quantity;
    }

    public async Task<IReadOnlyList<MovementReadDto>> GetHistoryAsync(
        int productId,
        CancellationToken ct)
    {
        if (await products.GetByIdAsync(productId, ct) is null)
            throw new NotFoundException("Produit", productId);

        var movements = await products.GetMovementsAsync(productId, ct);
        return movements
            .Select(m => new MovementReadDto(
                m.Id,
                m.Type,
                m.Quantity,
                new DateTimeOffset(DateTime.SpecifyKind(m.Date, DateTimeKind.Utc)),
                m.Reason,
                m.UserId))
            .ToList();
    }

    public Task<List<ProductReadDto>> GetAllAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}