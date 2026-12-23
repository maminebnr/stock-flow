using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Api.Errors;
public class DomainExceptionHandler(IProblemDetailsService pds) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx,
    Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (404, "Ressource introuvable"),
            ConflictException => (409, "Conflit"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Authentification refusée"),
            BusinessRuleException => (422, "Règle métier non respectée"),
            _ => (0, ""),
        };
        if (status == 0) return false;
        ctx.Response.StatusCode = status;
        var pd = new ProblemDetails { Status = status, Title = title, Detail = ex.Message };
        return await pds.TryWriteAsync(new() { HttpContext = ctx, ProblemDetails = pd });
    }
}