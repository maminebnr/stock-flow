namespace StockFlow.Domain.Entities;
public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public ICollection<ProductSupplier> ProductSuppliers { get; set; } = [];
}