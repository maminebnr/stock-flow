namespace StockFlow.Api.Security;

public static class Policies
{
public const string CanManageCatalog = nameof(CanManageCatalog);
public const string CanMoveStock = nameof(CanMoveStock);
public const string CanViewStats = nameof(CanViewStats);
}