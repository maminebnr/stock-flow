using StockFlow.Domain.Enums;
namespace StockFlow.Api.Security;
public static class Roles
{
public const string Admin = nameof(UserRole.Admin);
public const string Manager = nameof(UserRole.Manager);
public const string Storekeeper = nameof(UserRole.Storekeeper);
}