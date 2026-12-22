
namespace StockFlow.Domain.Entities;
public class ProductSupplier // N–N avec données
{
public int ProductId { get; set; }
public Product Product { get; set; } = null!;
public int SupplierId { get; set; }
public Supplier Supplier { get; set; } = null!;
public decimal UnitCost { get; set; }
public int LeadTimeDays { get; set; }
}