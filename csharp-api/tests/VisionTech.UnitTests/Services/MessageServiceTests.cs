using FluentAssertions;
using Moq;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Interfaces;
using Xunit;

namespace VisionTech.UnitTests.Services;

public class MessageServiceTests
{
    private readonly Mock<IMessageRepository> _mockMessageRepository;
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly IMessageService _messageService;

    public MessageServiceTests()
    {
        _mockMessageRepository = new Mock<IMessageRepository>(MockBehavior.Strict);
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _messageService = new MessageService(_mockMessageRepository.Object, _mockUserRepository.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnMessageDto()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var message = Message.Create(userId, "Test message", MessageType.Text);
        
        _mockMessageRepository.Setup(repo => repo.GetByIdAsync(messageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(message);
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Create("testuser", "test@example.com"));

        // Act
        var result = await _messageService.GetByIdAsync(messageId);

        // Assert
        result.Should().NotBeNull();
        result!.Content.Should().Be("Test message");
        result.Type.Should().Be("Text");
        result.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task GetRecentAsync_WithLimit_ShouldReturnMessages()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser", "test@example.com");
        var messages = new[]
        {
            Message.Create(userId, "Message 1"),
            Message.Create(userId, "Message 2")
        };

        _mockMessageRepository.Setup(repo => repo.GetRecentAsync(50, It.IsAny<CancellationToken>()))
            .ReturnsAsync(messages);
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _messageService.GetRecentAsync(50);

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldReturnMessageDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser", "test@example.com");
        var request = new CreateMessageRequest
        {
            UserId = userId,
            Content = "New message",
            Type = "Text"
        };

        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _mockMessageRepository.Setup(repo => repo.CreateAsync(It.IsAny<Message>(), It.IsAny<CancellationToken>()))
            .Returns<Message, CancellationToken>((msg, ct) => Task.FromResult(msg));

        // Act
        var result = await _messageService.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Content.Should().Be("New message");
        result.Type.Should().Be("Text");
        result.Username.Should().Be("testuser");
    }

    [Fact]
    public async Task CreateAsync_WithNonExistentUser_ShouldThrowValidationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new CreateMessageRequest
        {
            UserId = userId,
            Content = "New message"
        };

        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act & Assert
        Func<Task> act = async () => await _messageService.CreateAsync(request);
        await act.Should().ThrowAsync<DomainValidationException>()
            .WithMessage("User with id");
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        var message = Message.Create(Guid.NewGuid(), "Test message");
        
        _mockMessageRepository.Setup(repo => repo.GetByIdAsync(messageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(message);
        _mockMessageRepository.Setup(repo => repo.DeleteAsync(messageId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _messageService.DeleteAsync(messageId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        var messageId = Guid.NewGuid();
        _mockMessageRepository.Setup(repo => repo.GetByIdAsync(messageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Message?)null);

        // Act
        var result = await _messageService.DeleteAsync(messageId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetUnreadCountAsync_WithValidUserId_ShouldReturnCount()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockMessageRepository.Setup(repo => repo.GetUnreadCountAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        // Act
        var result = await _messageService.GetUnreadCountAsync(userId);

        // Assert
        result.Should().Be(5);
    }
}
