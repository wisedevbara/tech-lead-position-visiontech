using FluentAssertions;
using VisionTech.Application.DTOs;
using VisionTech.Application.Validators;
using VisionTech.Domain.Entities;
using Xunit;

namespace VisionTech.UnitTests.Validators;

public class DtoValidatorTests
{
    private readonly CreateUserValidator _createUserValidator = new();
    private readonly UpdateUserValidator _updateUserValidator = new();
    private readonly CreateMessageValidator _createMessageValidator = new();
    private readonly UpdateMessageValidator _updateMessageValidator = new();
    private readonly WebSocketMessageValidator _webSocketMessageValidator = new();

    [Fact]
    public void CreateUserValidator_WithValidData_ShouldPass()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "validuser",
            Email = "valid@example.com",
            FirstName = "Valid",
            LastName = "User"
        };

        // Act
        var result = _createUserValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateUserValidator_WithEmptyUsername_ShouldFail()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "",
            Email = "test@example.com"
        };

        // Act
        var result = _createUserValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
    }

    [Fact]
    public void CreateUserValidator_WithInvalidEmail_ShouldFail()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "validuser",
            Email = "invalid-email"
        };

        // Act
        var result = _createUserValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public void CreateUserValidator_WithShortUsername_ShouldFail()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "ab",
            Email = "test@example.com"
        };

        // Act
        var result = _createUserValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
    }

    [Fact]
    public void CreateUserValidator_WithInvalidCharsInUsername_ShouldFail()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "invalid-user",
            Email = "test@example.com"
        };

        // Act
        var result = _createUserValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
    }

    [Fact]
    public void CreateMessageValidator_WithValidData_ShouldPass()
    {
        // Arrange
        var request = new CreateMessageRequest
        {
            UserId = Guid.NewGuid(),
            Content = "Test message",
            Type = "Text"
        };

        // Act
        var result = _createMessageValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void CreateMessageValidator_WithEmptyContent_ShouldFail()
    {
        // Arrange
        var request = new CreateMessageRequest
        {
            UserId = Guid.NewGuid(),
            Content = ""
        };

        // Act
        var result = _createMessageValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Content");
    }

    [Fact]
    public void CreateMessageValidator_WithInvalidType_ShouldFail()
    {
        // Arrange
        var request = new CreateMessageRequest
        {
            UserId = Guid.NewGuid(),
            Content = "Test message",
            Type = "InvalidType"
        };

        // Act
        var result = _createMessageValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Type");
    }

    [Fact]
    public void UpdateUserValidator_WithValidData_ShouldPass()
    {
        // Arrange
        var request = new UpdateUserRequest
        {
            FirstName = "Updated",
            LastName = "Name"
        };

        // Act
        var result = _updateUserValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void UpdateMessageValidator_WithEmptyContent_ShouldFail()
    {
        // Arrange
        var request = new UpdateMessageRequest
        {
            Content = ""
        };

        // Act
        var result = _updateMessageValidator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void WebSocketMessageValidator_WithValidData_ShouldPass()
    {
        // Arrange
        var message = new WebSocketMessageDto
        {
            Type = "Text",
            Content = "Hello",
            UserId = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow
        };

        // Act
        var result = _webSocketMessageValidator.Validate(message);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void WebSocketMessageValidator_WithInvalidType_ShouldFail()
    {
        // Arrange
        var message = new WebSocketMessageDto
        {
            Type = "Invalid",
            Content = "Hello"
        };

        // Act
        var result = _webSocketMessageValidator.Validate(message);

        // Assert
        result.IsValid.Should().BeFalse();
    }
}
