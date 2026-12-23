//controller for stats
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Security;
using StockFlow.Infrastructure.Persistence;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Policy = Policies.CanViewStats)]
[Route("api/v{version:apiVersion}/[controller]")]
public class StatsController(AppDbContext db) : ControllerBase
{
    [HttpGet("stock-by-category")]
    public async Task<ActionResult<IEnumerable<dynamic>>> GetStockByCategory(CancellationToken ct)
    {
        var stats = await db.Categories.Select(c => new
        {
            Category = c.Name,
            ProductCount = c.Products.Count,
            TotalUnits = c.Products.Sum(p => p.Quantity),
            StockValue = c.Products.Sum(p => p.Price * p.Quantity),
            LowStock = c.Products.Count(p => p.Quantity <= p.ReorderLevel)
        })
 .OrderByDescending(x => x.StockValue)
 .ToListAsync(ct);
        return Ok(stats);
    }

}