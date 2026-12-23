namespace StockFlow.Domain.Entities;

public class RefreshToken
{
    public int Id { get; private set; }
    public string TokenHash { get; private set; } = string.Empty; // jamais le jeton lui-même
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    private RefreshToken() { } // EF Core
    internal RefreshToken(string tokenHash, DateTime expiresAt) // créé par User
    {
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }
    // Une méthode et non une propriété : EF Core n'essaie pas d'en faire une colonne
    public bool IsActiveAt(DateTime now) => RevokedAt is null && now < ExpiresAt;
    public void Revoke(DateTime now) => RevokedAt ??= now;
}
