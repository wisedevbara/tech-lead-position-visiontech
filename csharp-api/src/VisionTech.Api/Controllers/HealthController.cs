using Microsoft.AspNetCore.Mvc;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;

namespace VisionTech.Api.Controllers;

/// <summary>
/// Health check controller - simple endpoint to verify API is running
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(200)]
    public IActionResult Get()
    {
        _logger.LogDebug("Health check requested");
        return Ok(new HealthCheckResponse
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0",
            Uptime = DateTime.UtcNow - DateTime.UtcNow // This would be actual uptime in production
        });
    }
}

public class HealthCheckResponse
{
    public string Status { get; set; } = "Healthy";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Version { get; set; } = "1.0.0";
    public TimeSpan Uptime { get; set; }
}
