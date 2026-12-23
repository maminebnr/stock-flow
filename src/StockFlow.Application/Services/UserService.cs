using AutoMapper;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Application.Services;
public interface IUserService
{
Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct);
Task ChangeRoleAsync(int currentUserId, int id, UserRole role, CancellationToken ct);
Task DeactivateAsync(int currentUserId, int id, CancellationToken ct);
Task ActivateAsync(int id, CancellationToken ct);
}
public class UserService(IUserRepository users, IUnitOfWork uow, IMapper mapper) : IUserService
{
public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct)
=> mapper.Map<List<UserDto>>(await users.GetAllAsync(ct));
public async Task ChangeRoleAsync(int currentUserId, int id, UserRole role, CancellationToken ct)
{
if (currentUserId == id)
throw new BusinessRuleException("Vous ne pouvez pas modifier votre propre rôle");
var user = await FindAsync(id, ct);
user.ChangeRole(role);
user.RevokeAllRefreshTokens(DateTime.UtcNow); // le nouveau rôle s'applique à la reconnexion
await uow.SaveChangesAsync(ct);
}
public async Task DeactivateAsync(int currentUserId, int id, CancellationToken ct)
{
if (currentUserId == id)
throw new BusinessRuleException("Vous ne pouvez pas désactiver votre propre compte");
var user = await FindAsync(id, ct);
user.Deactivate();
await uow.SaveChangesAsync(ct);
}
public async Task ActivateAsync(int id, CancellationToken ct)
{
var user = await FindAsync(id, ct);
user.Activate();
await uow.SaveChangesAsync(ct);
}
private async Task<User> FindAsync(int id, CancellationToken ct)
=> await users.GetByIdAsync(id, ct) ?? throw new NotFoundException("Utilisateur", id);
}