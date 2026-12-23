using AutoMapper;
using Microsoft.Extensions.Options;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
using StockFlow.Application.Settings;
using StockFlow.Domain.Entities;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Application.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct);
    Task<AuthResponseDto> RefreshAsync(string refreshToken, CancellationToken ct);
    Task LogoutAsync(int userId, CancellationToken ct);
    Task<UserDto> GetMeAsync(int userId, CancellationToken ct);
}
public class AuthService(
IUserRepository users,
IPasswordService passwords,
ITokenService tokens,
IUnitOfWork uow,
IMapper mapper,
IOptions<JwtSettings> jwt) : IAuthService
{
    // Même message pour « email inconnu » et « mauvais mot de passe »
    private const string InvalidCredentials = "Email ou mot de passe incorrect";
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        var email = Normalize(dto.Email);
        if (await users.EmailExistsAsync(email, ct))
            throw new ConflictException("Un compte existe déjà avec cet email");
        var user = User.Create(email, dto.FullName); // toujours Storekeeper
        user.SetPasswordHash(passwords.Hash(user, dto.Password));
        users.Add(user);
        return await IssueTokensAsync(user, ct); // un seul SaveChanges
    }
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(Normalize(dto.Email), ct);
        if (user is null || !user.IsActive || !passwords.Verify(user, dto.Password))
            throw new UnauthorizedException(InvalidCredentials);
        user.RecordLogin(DateTime.UtcNow);
        return await IssueTokensAsync(user, ct);
    }
    public async Task<AuthResponseDto> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var stored = await users.GetRefreshTokenAsync(tokens.HashToken(refreshToken), ct)
        ?? throw new UnauthorizedException("Refresh token invalide");
        var user = stored.User;
        var now = DateTime.UtcNow;
        // Un jeton déjà utilisé revient : quelqu'un l'a copié. On ferme tout.
        if (stored.RevokedAt is not null)
        {
            user.RevokeAllRefreshTokens(now);
            await uow.SaveChangesAsync(ct);
            throw new UnauthorizedException(
            "Refresh token déjà utilisé : toutes les sessions ont été fermées");
        }
        if (!stored.IsActiveAt(now) || !user.IsActive)
            throw new UnauthorizedException("Refresh token expiré");
        stored.Revoke(now); // rotation
        return await IssueTokensAsync(user, ct);
    }
    public async Task LogoutAsync(int userId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
        ?? throw new NotFoundException("Utilisateur", userId);
        user.RevokeAllRefreshTokens(DateTime.UtcNow);
        await uow.SaveChangesAsync(ct);
    }
    public async Task<UserDto> GetMeAsync(int userId, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(userId, ct)
        ?? throw new NotFoundException("Utilisateur", userId);
        return mapper.Map<UserDto>(user);
    }
    private async Task<AuthResponseDto> IssueTokensAsync(User user, CancellationToken ct)
    {
        var (refreshToken, refreshHash) = tokens.CreateRefreshToken();
        user.AddRefreshToken(refreshHash, DateTime.UtcNow.AddDays(jwt.Value.RefreshTokenDays));
        await uow.SaveChangesAsync(ct);
        // Après SaveChanges : un nouvel utilisateur a maintenant son Id, utilisé dans "sub"
        var (accessToken, expiresAt) = tokens.CreateAccessToken(user);
        return new AuthResponseDto(accessToken, expiresAt, refreshToken, mapper.Map<UserDto>(user));
    }
    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}