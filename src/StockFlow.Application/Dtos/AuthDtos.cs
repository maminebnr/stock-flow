using System.ComponentModel.DataAnnotations;
using StockFlow.Domain.Enums;

namespace StockFlow.Application.Dtos;

public record RegisterDto
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; init; } = "";
    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; init; } = "";
    [Required, StringLength(100, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$",
    ErrorMessage = "Le mot de passe doit contenir au moins une lettre et un chiffre")]
    public string Password { get; init; } = "";
    // Pas de Role : impossible de s'inscrire Admin (OWASP API3)
}
public record LoginDto
{
    [Required, EmailAddress] public string Email { get; init; } = "";
    [Required] public string Password { get; init; } = "";
}
public record RefreshDto
{
    [Required] public string RefreshToken { get; init; } = "";
}
public record ChangeRoleDto
{
    [EnumDataType(typeof(UserRole))] public UserRole Role { get; init; }
}
public record UserDto(int Id, string Email, string FullName, UserRole Role,
bool IsActive, DateTime? LastLoginAt);
public record AuthResponseDto(string AccessToken, DateTime AccessTokenExpiresAt,
string RefreshToken, UserDto User);