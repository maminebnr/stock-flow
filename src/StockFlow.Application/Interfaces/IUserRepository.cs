using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;
public interface IUserRepository
{
Task<User?> GetByEmailAsync(string email, CancellationToken ct);
Task<User?> GetByIdAsync(int id, CancellationToken ct); // avec ses jetons
Task<bool> EmailExistsAsync(string email, CancellationToken ct);
Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash, CancellationToken ct);
Task<List<User>> GetAllAsync(CancellationToken ct);
void Add(User user);
}