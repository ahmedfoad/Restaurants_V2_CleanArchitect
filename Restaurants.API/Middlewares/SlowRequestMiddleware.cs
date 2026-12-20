using System.Diagnostics;

namespace Restaurants.API.Middlewares;

public sealed class SlowRequestMiddleware(
    RequestDelegate next,
    ILogger<SlowRequestMiddleware> logger)
{
    private static readonly TimeSpan Threshold = TimeSpan.FromMilliseconds(500);

    public async Task InvokeAsync(HttpContext context)
    {
        var start = Stopwatch.GetTimestamp();
        var failed = false;

        try
        {
            await next(context);
        }
        catch
        {
            failed = true;
            throw;
        }
        finally
        {
            var elapsed = Stopwatch.GetElapsedTime(start);

            if (elapsed > Threshold)
            {
                logger.LogWarning(
                    "Slow request: {Method} {Endpoint} responded {StatusCode} in {ElapsedMs:0.0} ms (threshold {ThresholdMs} ms). TraceId: {TraceId}",
                    context.Request.Method,
                    context.GetEndpoint()?.DisplayName ?? context.Request.Path.Value,
                    failed ? StatusCodes.Status500InternalServerError : context.Response.StatusCode,
                    elapsed.TotalMilliseconds,
                    Threshold.TotalMilliseconds,
                    context.TraceIdentifier);
            }
        }
    }
}

