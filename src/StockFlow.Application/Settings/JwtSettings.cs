using System.ComponentModel.DataAnnotations;

namespace StockFlow.Application.Settings;

public class JwtSettings
{
    public const string Section = "Jwt";
    [Required] public string Issuer { get; init; } = "";
    [Required] public string Audience { get; init; } = "";
    [Required, MinLength(32)] public string Key { get; init; } = ""; // User Secrets
    [Range(1, 1440)] public int AccessTokenMinutes { get; init; } = 30;
    [Range(1, 90)] public int RefreshTokenDays { get; init; } = 7;
}