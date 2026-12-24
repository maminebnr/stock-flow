using Serilog.Context;
namespace StockFlow.Api.Middlewares;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string Header = "X-Correlation-Id";
    public async Task InvokeAsync(HttpContext ctx)
    {
        // Le front peut fournir son identifiant : on le réutilise s'il est propre
        var received = ctx.Request.Headers[Header].FirstOrDefault();
        var id = IsValid(received) ? received! : Guid.NewGuid().ToString("N");
        // Écrit au dernier moment, juste avant l'envoi des en-têtes
        ctx.Response.OnStarting(() =>
        {
            ctx.Response.Headers[Header] = id;
            return Task.CompletedTask;
        });
        using (LogContext.PushProperty("CorrelationId", id))
            await next(ctx); // la suite du pipeline
    }
    // Jamais de texte libre venu du client dans les logs
    private static bool IsValid(string? id)
    => id is { Length: > 0 and <= 64 } && id.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');
}