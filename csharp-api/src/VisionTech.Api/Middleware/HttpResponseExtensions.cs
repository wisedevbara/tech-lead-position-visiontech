using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Primitives;

namespace VisionTech.Api.Middleware;

/// <summary>
/// Extension class for HttpResponse to add headers
/// </summary>
public static class HttpResponseExtensions
{
    public static void AddSecurityHeaders(this HttpResponse response)
    {
        response.Headers.Append("X-Content-Type-Options", "nosniff");
        response.Headers.Append("X-Frame-Options", "DENY");
        response.Headers.Append("X-XSS-Protection", "1; mode=block");
        response.Headers.Append("Referrer-Policy", "no-referrer");
        response.Headers.Append("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
        response.Headers.Append("Cache-Control", "no-store, no-cache, must-revalidate");
    }
}
