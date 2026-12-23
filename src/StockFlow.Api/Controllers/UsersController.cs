using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Security;
using StockFlow.Application.Dtos;
using StockFlow.Application.Services;
namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(Roles = Roles.Admin)]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken ct)
    => Ok(await service.GetAllAsync(ct));
    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> ChangeRole(int id, ChangeRoleDto dto, CancellationToken ct)
    {
        await service.ChangeRoleAsync(User.GetUserId(), id, dto.Role, ct);
        return NoContent();
    }
    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        await service.DeactivateAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        await service.ActivateAsync(id, ct);
        return NoContent();
    }
}