using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Extensions;
using StockFlow.Api.Security;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;

namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products/{productId:int}/movements")]
[Authorize]
public class StockMovementsController(IProductService stock) : ControllerBase
{
    [Authorize(Policy = Policies.CanMoveStock)]
    [HttpPost]
    [EvictCatalog] // nouveau : la quantité est dans la liste
    public async Task<ActionResult<MovementResultDto>> Record(
        int productId,
        MovementCreateDto dto,
        CancellationToken ct)
        => Ok(new MovementResultDto(
            await stock.RecordMovementAsync(productId, dto, User.GetUserId(), ct)));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MovementReadDto>>> History(
        int productId,
        CancellationToken ct)
        => Ok(await stock.GetHistoryAsync(productId, ct));
}
