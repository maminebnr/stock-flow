using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Dtos;
using StockFlow.Infrastructure.Persistence;

//controller for stock movements

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/stock-movements")]
public class StockMovementsController(AppDbContext db) : ControllerBase
{
    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetLowStock(CancellationToken ct)
    {
        var items = await db.Products.AsNoTracking()
        .Where(p => p.IsActive && p.Quantity <= p.ReorderLevel)
        .OrderBy(p => p.Quantity).ToListAsync(ct);
        return Ok(items.Select(p => p.ToReadDto()));
    }
}