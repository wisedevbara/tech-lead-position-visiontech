using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;

namespace VisionTech.Infrastructure.WebSocket;

/// <summary>
/// WebSocket middleware for handling real-time messaging
/// </summary>
public class WebSocketMiddleware
{
    private readonly RequestDelegate _next;

    public WebSocketMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public async Task InvokeAsync(HttpContext context, IWebSocketService webSocketService)
    {
        if (context.WebSockets.IsWebSocketRequest)
        {
            var webSocket = await context.WebSockets.AcceptWebSocketAsync();
            var connectionId = context.Connection.Id;

            // In a real implementation, you would authenticate the user here
            // For demo purposes, we'll use a default user ID
            var userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
            
            await webSocketService.OnConnectedAsync(connectionId, userId);

            var cancellationToken = context.RequestAborted;
            var buffer = new byte[1024 * 4];

            while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var result = await webSocket.ReceiveAsync(
                        new ArraySegment<byte>(buffer), cancellationToken);

                    if (result.EndOfMessage && result.Count > 0)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        var dto = await webSocketService.ParseMessageAsync(message);

                        // Save message to database
                        await webSocketService.SaveMessageAsync(dto, cancellationToken);

                        // Broadcast back to client (echo)
                        await webSocketService.BroadcastMessageAsync(dto, cancellationToken);

                        var response = JsonSerializer.Serialize(dto);
                        await webSocket.SendAsync(
                            new ArraySegment<byte>(Encoding.UTF8.GetBytes(response)),
                            WebSocketMessageType.Text,
                            true,
                            cancellationToken);
                    }

                    if (result.CloseStatus.HasValue)
                    {
                        await webSocketService.OnDisconnectedAsync(connectionId);
                        await webSocket.CloseAsync(
                            result.CloseStatus.Value,
                            result.CloseStatusDescription,
                            cancellationToken);
                    }
                }
                catch (WebSocketException)
                {
                    await webSocketService.OnDisconnectedAsync(connectionId);
                    break;
                }
                catch (Exception)
                {
                    await webSocketService.OnDisconnectedAsync(connectionId);
                    break;
                }
            }
        }
        else
        {
            await _next(context);
        }
    }
}

/// <summary>
/// Extension method to add WebSocket middleware
/// </summary>
public static class WebSocketMiddlewareExtensions
{
    public static IApplicationBuilder UseWebSocketMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<WebSocketMiddleware>();
    }
}
