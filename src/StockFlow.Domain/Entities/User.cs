using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;

namespace StockFlow.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; } = UserRole.Storekeeper;
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];
    private User() { } // EF Core
    public static User Create(string email, string fullName,
    UserRole role = UserRole.Storekeeper)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new BusinessRuleException("Email invalide");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new BusinessRuleException("Le nom complet est obligatoire");
        return new User
        {
            Email = email.Trim().ToLowerInvariant(), // une seule forme en base
            FullName = fullName.Trim(),
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }
    public void SetPasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new BusinessRuleException("Empreinte de mot de passe vide");
        PasswordHash = hash;
    }
    public void ChangeRole(UserRole role) => Role = role;
    public void RecordLogin(DateTime now) => LastLoginAt = now;
    public void Activate() => IsActive = true;
    public void Deactivate()
    {
        IsActive = false;
        RevokeAllRefreshTokens(DateTime.UtcNow); // déconnecte partout
    }
    public RefreshToken AddRefreshToken(string tokenHash, DateTime expiresAt)
    {
        var token = new RefreshToken(tokenHash, expiresAt);
        RefreshTokens.Add(token);
        return token;
    }
    public void RevokeAllRefreshTokens(DateTime now)
    {
        foreach (var token in RefreshTokens.Where(t => t.RevokedAt is null))
            token.Revoke(now);
    }
}