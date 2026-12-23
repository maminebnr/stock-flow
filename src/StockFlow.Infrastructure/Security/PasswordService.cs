using Microsoft.AspNetCore.Identity;
using StockFlow.Application.Interfaces;
using StockFlow.Domain.Entities;
namespace StockFlow.Infrastructure.Security;
// PBKDF2 avec HMAC-SHA512, 100 000 itérations, sel aléatoire de 128 bits
public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();
    public string Hash(User user, string password)
    => _hasher.HashPassword(user, password);
    public bool Verify(User user, string password)
    => _hasher.VerifyHashedPassword(user, user.PasswordHash, password)
    != PasswordVerificationResult.Failed;
}