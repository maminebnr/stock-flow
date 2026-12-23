using System.ComponentModel.DataAnnotations;

namespace StockFlow.Application.Dtos;
public record ProductReadDto(int Id, string Sku, string Name,
decimal Price, int Quantity, int ReorderLevel,
bool IsActive, bool IsLowStock);
public record ProductCreateDto
{
[Required, RegularExpression(@"^PRD-\d{3,}$")]
public string Sku { get; init; } = "";
[Required, StringLength(100, MinimumLength = 2)]
public string Name { get; init; } = "";

[StringLength(100, MinimumLength = 5)]
public string Description { get; init; } = "";
[Range(0.01, 1_000_000)] public decimal Price { get; init; }
[Range(0, int.MaxValue)] public int Quantity { get; init; }
[Range(1, int.MaxValue)] public int CategoryId { get; init; }
}

public record MovementCreateDto
{
    [EnumDataType(typeof(MovementType))]
    public MovementType Type { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [StringLength(500)]
    public string? Reason { get; init; }
}

public sealed record MovementResultDto(int Quantity);

public sealed record MovementReadDto(
    int Id,
    MovementType Type,
    int Quantity,
    DateTimeOffset Date,
    string? Reason,
    int? UserId);