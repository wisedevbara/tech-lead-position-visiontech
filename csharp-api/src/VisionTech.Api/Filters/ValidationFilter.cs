using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using FluentValidation;

namespace VisionTech.Api.Filters;

/// <summary>
/// Custom validation filter that handles FluentValidation validation failures
/// </summary>
public class ValidationFilter : IAsyncActionFilter
{
    private readonly ILogger<ValidationFilter> _logger;

    public ValidationFilter(ILogger<ValidationFilter> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Check for validation failures
        var endpoint = context.HttpContext.GetEndpoint();
        var validationResult = endpoint?.Metadata?.GetMetadata<FluentValidation.Results.ValidationResult>();

        if (validationResult is not null && !validationResult.IsValid)
        {
            _logger.LogWarning("Validation failed: {Errors}", 
                string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            context.Result = new BadRequestObjectResult(new ValidationProblemDetails
            {
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest,
                Errors = errors
            });
            return;
        }

        await next();
    }
}
