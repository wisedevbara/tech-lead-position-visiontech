using System.Text.Json.Serialization;
using System.Text.Json.Serialization;

#nullable disable
#nullable enable

namespace VisionTech.Api;

/// <summary>
/// Strongly-typed configuration for JWT settings
/// </summary>
public class JwtSettings
{
    public string SecretKey { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int ExpiryMinutes { get; set; } = 60;
}

/// <summary>
/// Options for WebSocket connections
/// </summary>
public class WebSocketOptions
{
    public int MaxConnections { get; set; } = 100;
    public int MessageMaxSize { get; set; } = 65536;
    public int KeepAliveIntervalSeconds { get; set; } = 10;
}

/// <summary>
/// Kestrel server configuration
/// </summary>
public class KestrelOptions
{
    public KestrelLimits Limits { get; set; } = new();
}

public class KestrelLimits
{
    public long MaxRequestBodySize { get; set; } = 10485760;
    public int MaxRequestHeadersCount { get; set; } = 100;
    public int MaxRequestFormCount { get; set; } = 128;
}

/// <summary>
/// Configuration extensions for easy access
/// </summary>
public static class ConfigurationExtensions
{
    public static JwtSettings GetJwtSettings(this IConfiguration configuration)
    {
        return configuration.Get<JwtSettings>() ?? throw new InvalidOperationException("JWT settings not configured");
    }
}
