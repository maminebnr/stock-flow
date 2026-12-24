using System.Diagnostics;
namespace StockFlow.Api.Middlewares;

public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    private const int SlowMs = 500;
    public async Task InvokeAsync(HttpContext ctx)
    {
        var start = Stopwatch.GetTimestamp();
        try
        {
            await next(ctx);
        }
        finally // même si la suite lève une exception
        {
            var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            if (elapsed > SlowMs)
                logger.LogWarning("Requête lente {Method} {Path} : {Elapsed:0} ms",
                ctx.Request.Method, ctx.Request.Path, elapsed);
        }
    }
}
