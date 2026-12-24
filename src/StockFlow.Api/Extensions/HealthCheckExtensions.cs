using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
namespace StockFlow.Api.Extensions;

public static class HealthCheckExtensions
{
    public static void MapStockFlowHealthChecks(this WebApplication app)
    {
        // Aucun contrôle : si le processus répond, il est vivant
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = WriteJson
        });
        // Les contrôles marqués "ready" : la base de données
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = WriteJson
        });
    }
    private static Task WriteJson(HttpContext ctx, HealthReport report)
    => ctx.Response.WriteAsJsonAsync(new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            durationMs = Math.Round(e.Value.Duration.TotalMilliseconds)
        })
    });
}
