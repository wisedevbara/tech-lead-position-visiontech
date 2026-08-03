using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace VisionTech.Api.Filters;

/// <summary>
/// Action filter that measures and logs action execution time
/// </summary>
public class TimingFilter : IAsyncActionFilter
{
    private readonly ILogger<TimingFilter> _logger;

    public TimingFilter(ILogger<TimingFilter> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        
        await next();
        
        stopwatch.Stop();
        _logger.LogInformation("Action {Controller}.{Action} took {ElapsedMs}ms",
            context.Controller.GetType().Name,
            context.ActionDescriptor.DisplayName,
            stopwatch.ElapsedMilliseconds);
    }
}
