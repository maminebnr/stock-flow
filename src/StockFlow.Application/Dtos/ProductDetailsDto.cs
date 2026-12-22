namespace StockFlow.Application.Dtos;

public record ProductDetailsDto{
    public int Id { get; init; }
    public string Sku { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Quantity { get; init; }
    public int ReorderLevel { get; init; }
    public bool IsActive { get; init; }
    public string CategoryName { get; init; } = string.Empty;
}