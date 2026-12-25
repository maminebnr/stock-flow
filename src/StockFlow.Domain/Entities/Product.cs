namespace StockFlow.Domain.Entities;

using StockFlow.Domain.Exceptions;
public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; } = 5;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<ProductSupplier> ProductSuppliers { get; set; } = [];
    public ICollection<StockMovement> Movements { get; set; } = [];


    public StockMovement ApplyMovement(MovementType type, int quantity,
    string? reason, int? userId)
    {
        if (quantity <= 0) throw new BusinessRuleException("Quantité positive");
        var newQty = type switch
        {
            MovementType.In => Quantity + quantity,
            MovementType.Out => Quantity - quantity,
            MovementType.Adjust => quantity,
            _ => throw new BusinessRuleException("Type inconnu")
        };
        if (newQty < 0) throw new BusinessRuleException(
        $"Stock insuffisant : {Quantity} disponible(s)");
        Quantity = newQty; UpdatedAt = DateTime.UtcNow;
        var m = new StockMovement
        {
            Type = type,
            Quantity = quantity,
            Reason = reason,
            UserId = userId
        };
        Movements.Add(m);
        return m;
    }
public static Product Create(
    string sku,
    string name,
    string? description,
    decimal price,
    int initialQuantity,
    int reorderLevel,
    int categoryId)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new BusinessRuleException("Le SKU est obligatoire");

        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Le nom du produit est obligatoire");

        if (price < 0)
            throw new BusinessRuleException("Le prix ne peut pas être négatif");

        if (initialQuantity < 0)
            throw new BusinessRuleException("La quantité initiale ne peut pas être négative");

        if (categoryId <= 0)
            throw new BusinessRuleException("Catégorie invalide");

        return new Product
        {
            Sku = sku,
            Name = name,
            Description = description,
            Price = price,
            Quantity = initialQuantity,
            ReorderLevel = reorderLevel,
            CategoryId = categoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }    
}