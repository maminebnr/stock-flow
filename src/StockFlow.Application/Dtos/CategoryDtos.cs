using System.ComponentModel.DataAnnotations;

namespace StockFlow.Application.Dtos;

public sealed record CategoryReadDto(int Id, string Name);

public sealed record CategoryCreateDto
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;
}

public sealed record CategoryUpdateDto
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;
}
