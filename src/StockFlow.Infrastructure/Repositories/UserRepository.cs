using Microsoft.EntityFrameworkCore;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    => db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
    public Task<User?> GetByIdAsync(int id, CancellationToken ct)
    => db.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Id == id, ct);
    public Task<bool> EmailExistsAsync(string email, CancellationToken ct)
    => db.Users.AnyAsync(u => u.Email == email, ct);
    // Le jeton, son utilisateur, et tous les jetons de celui-ci (pour tout révoquer si besoin)
    public Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash, CancellationToken ct)
    => db.RefreshTokens
    .Include(t => t.User).ThenInclude(u => u.RefreshTokens)
    .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);
    public Task<List<User>> GetAllAsync(CancellationToken ct)
    => db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync(ct);
    public void Add(User user) => db.Users.Add(user);
}