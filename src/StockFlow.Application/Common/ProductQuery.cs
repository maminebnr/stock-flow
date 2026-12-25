using System.ComponentModel.DataAnnotations;

namespace StockFlow.Application.Common;
public class ProductQuery
{
[Range(1, 1_000_000)] public int Page { get; init; } = 1;
[Range(1, 100)] public int PageSize { get; init; } = 20; // plafond : OWASP API4
[StringLength(100)] public string? Search { get; init; }
public int? CategoryId { get; init; }
public bool ActiveOnly { get; init; }
[StringLength(20)] public string? Sort { get; init; } // "name", "-price"
}