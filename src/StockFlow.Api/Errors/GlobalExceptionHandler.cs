using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace StockFlow.Api.Errors;
// Le dernier filet : tout ce que DomainExceptionHandler n'a pas reconnu est un bug
public class GlobalExceptionHandler(IProblemDetailsService problemDetails,
ILogger<GlobalExceptionHandler> logger, IHostEnvironment env) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        // Le client a fermé la connexion : ce n'est pas un bug
        if (ex is OperationCanceledException && ctx.RequestAborted.IsCancellationRequested)
        {
            ctx.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            return true;
        }
        // L'exception complète va dans les logs, jamais dans la réponse
        logger.LogError(ex, "Erreur non gérée sur {Method} {Path}",
        ctx.Request.Method, ctx.Request.Path);
        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            Exception = ex,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erreur interne",
                Detail = env.IsDevelopment()
        ? ex.Message
        : "Contactez le support en indiquant le traceId."
            }
        });
    }
}