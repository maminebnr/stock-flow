using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Application.Services;

public sealed class CategoryService(
    ICategoryRepository categories,
    IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryReadDto>> GetAllAsync(CancellationToken ct)
    {
        var items = await categories.GetAllAsync(ct);
        return items.Select(ToDto).ToList();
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
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Catégorie", id);

        if (await categories.HasProductsAsync(id, ct))
            throw new ConflictException("Impossible de supprimer une catégorie contenant des produits");

        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static CategoryReadDto ToDto(Category category)
        => new(category.Id, category.Name);
}
