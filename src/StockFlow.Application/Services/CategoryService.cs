using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Services;

public sealed class CategoryService(
    ICategoryRepository categories,
    IUnitOfWork unitOfWork, IMapper mapper,
    IMemoryCache cache)
     : ICategoryService
{
    private const string CacheKey = "categories:all";
    public async Task<IReadOnlyList<CategoryReadDto>> GetAllAsync(CancellationToken ct)
    {
        if (cache.TryGetValue(CacheKey, out IReadOnlyList<CategoryReadDto>? cached) && cached is not null)
            return cached; // aucune requête SQL
        var list = mapper.Map<List<CategoryReadDto>>(await categories.GetAllAsync(ct));
        cache.Set(CacheKey, (IReadOnlyList<CategoryReadDto>)list, TimeSpan.FromMinutes(10));
        return list;
    }

    public async Task<CategoryReadDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Catégorie", id);
        return ToDto(category);
    }

    public async Task<CategoryReadDto> CreateAsync(CategoryCreateDto dto, CancellationToken ct)
    {
        if (await categories.NameExistsAsync(dto.Name, null, ct))
            throw new ConflictException($"La catégorie {dto.Name} existe déjà");

        var category = new Category { Name = dto.Name };
        categories.Add(category);
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(CacheKey);
        return ToDto(category);
    }

    public async Task UpdateAsync(int id, CategoryUpdateDto dto, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Catégorie", id);

        if (await categories.NameExistsAsync(dto.Name, id, ct))
            throw new ConflictException($"La catégorie {dto.Name} existe déjà");

        category.Name = dto.Name;
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(CacheKey);

    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Catégorie", id);

        if (await categories.HasProductsAsync(id, ct))
            throw new ConflictException("Impossible de supprimer une catégorie contenant des produits");

        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);
        cache.Remove(CacheKey);

    }

    private static CategoryReadDto ToDto(Category category)
        => new(category.Id, category.Name);
}
