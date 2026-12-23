using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Security;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize] // fermé par défaut
public class ProductsController(IProductService service) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetAll(
    [FromQuery] string? search, [FromQuery] bool activeOnly, CancellationToken ct)
    //=> Ok(await service.GetAllAsync(search, activeOnly, ct));
    => Ok(await service.GetAllAsync(ct));
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductReadDto>> GetById(int id, CancellationToken ct)
    => Ok(await service.GetDetailsAsync(id, ct));
    [HttpGet("{id:int}/details")] // prix d'achat : connecté
    public async Task<ActionResult<ProductDetailsDto>> GetDetails(int id, CancellationToken ct)
    => Ok(await service.GetDetailsAsync(id, ct));
    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetLowStock(CancellationToken ct)
    => Ok(await service.GetLowStockAsync(ct));
    [Authorize(Policy = Policies.CanManageCatalog)]
    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> Create(ProductCreateDto dto, CancellationToken ct)
    {
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }
    [Authorize(Policy = Policies.CanManageCatalog)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto, CancellationToken ct)
    {
        await service.UpdateAsync(id, dto, ct);
        return NoContent();
    }
    /*[Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }*/
}