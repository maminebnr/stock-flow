using System.Security.Claims;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Api.Security;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    => int.TryParse(user.FindFirst("sub")?.Value, out var id)
    ? id
    : throw new UnauthorizedException("Jeton sans identifiant utilisateur");
}