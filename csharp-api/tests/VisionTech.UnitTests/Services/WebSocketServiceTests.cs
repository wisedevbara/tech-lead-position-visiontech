using FluentAssertions;
using System.Text.Json;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;
using Xunit;

namespace VisionTech.UnitTests.Services;

public class WebSocketServiceTests
{
    private readonly WebSocketService _webSocketService;
    private readonly Mock<IMessageRepository> _mockMessageRepository;
    private readonly Mock<IUserRepository> _mockUserRepository;

    public WebSocketServiceTests()
    {
        _mockMessageRepository = new Mock<IMessageRepository>();
        _mockUserRepository = new Mock<IUserRepository>();
        _webSocketService = new WebSocketService(_mockMessageRepository.Object, _mockUserRepository.Object);
    }

    [Fact]
    public async Task OnConnectedAsync_ShouldRegisterConnection()
    {
        // Arrange
        var connectionId = "conn-123";
        var userId = Guid.NewGuid();

        // Act
        await _webSocketService.OnConnectedAsync(connectionId, userId);
        var connections = await _webSocketService.GetActiveConnectionsAsync();

        // Assert
        connections.Should().Contain(connectionId);
    }

    [Fact]
    public async Task OnDisconnectedAsync_ShouldRemoveConnection()
    {
        // Arrange
        var connectionId = "conn-456";
        var userId = Guid.NewGuid();
        await _webSocketService.OnConnectedAsync(connectionId, userId);

        // Act
        await _webSocketService.OnDisconnectedAsync(connectionId);
        var connections = await _webSocketService.GetActiveConnectionsAsync();

        // Assert
        connections.Should().NotContain(connectionId);
    }

    [Fact]
    public async Task ParseMessageAsync_WithValidJson_ShouldReturnDto()
    {
        // Arrange
        var json = JsonSerializer.Serialize(new WebSocketMessageDto
        {
            Type = "Text",
            Content = "Hello WebSocket",
            UserId = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow
        });

        // Act
        var result = await _webSocketService.ParseMessageAsync(json);

        // Assert
        result.Should().NotBeNull();
        result.Type.Should().Be("Text");
        result.Content.Should().Be("Hello WebSocket");
    }

    [Fact]
    public async Task ParseMessageAsync_WithInvalidJson_ShouldThrowArgumentException()
    {
        // Arrange
        var json = "not valid json";

        // Act & Assert
        Func<Task> act = async () => await _webSocketService.ParseMessageAsync(json);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Invalid JSON format");
    }

    [Fact]
    public async Task ParseMessageAsync_WithEmptyMessage_ShouldThrowArgumentException()
    {
        // Arrange
        var json = "";

        // Act & Assert
        Func<Task> act = async () => await _webSocketService.ParseMessageAsync(json);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Message cannot be empty");
    }

    [Fact]
    public async Task ParseMessageAsync_WithNullMessage_ShouldThrowArgumentException()
    {
        // Arrange
        var json = "   ";

        // Act & Assert
        Func<Task> act = async () => await _webSocketService.ParseMessageAsync(json);
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Message cannot be empty");
    }
}
