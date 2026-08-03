using FluentAssertions;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Exceptions;
using Xunit;

namespace VisionTech.UnitTests.Entities;

public class MessageTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var content = "Hello, World!";
        var type = MessageType.Text;

        // Act
        var message = Message.Create(userId, content, type);

        // Assert
        message.Id.Should().NotBeEmpty();
        message.UserId.Should().Be(userId);
        message.Content.Should().Be(content);
        message.Type.Should().Be(type);
        message.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithDefaultType_ShouldBeText()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var content = "Test message";

        // Act
        var message = Message.Create(userId, content);

        // Assert
        message.Type.Should().Be(MessageType.Text);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyContent_ShouldThrowDomainException(string content)
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var act = () => Message.Create(userId, content);
        act.Should().Throw<DomainException>()
            .WithMessage("Message content cannot be empty");
    }

    [Fact]
    public void Create_WithNullContent_ShouldThrowDomainException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var act = () => Message.Create(userId, null!);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithContentExceedingMaxLength_ShouldThrowDomainException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var content = new string('a', 10001); // 10001 characters

        // Act & Assert
        var act = () => Message.Create(userId, content);
        act.Should().Throw<DomainException>()
            .WithMessage("Message content exceeds maximum length");
    }

    [Fact]
    public void Create_WithReplyToId_ShouldSetReplyToId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var content = "Reply message";
        var replyToId = Guid.NewGuid();

        // Act
        var message = Message.Create(userId, content, MessageType.Text, replyToId);

        // Assert
        message.ReplyToId.Should().Be(replyToId);
    }

    [Fact]
    public void UpdateContent_WithValidContent_ShouldUpdateContentAndTimestamp()
    {
        // Arrange
        var message = Message.Create(Guid.NewGuid(), "Original content");
        var newContent = "Updated content";

        // Act
        message.UpdateContent(newContent);

        // Assert
        message.Content.Should().Be(newContent);
        message.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateContent_WithEmptyContent_ShouldThrowDomainException(string content)
    {
        // Arrange
        var message = Message.Create(Guid.NewGuid(), "Original");

        // Act & Assert
        var act = () => message.UpdateContent(content);
        act.Should().Throw<DomainException>()
            .WithMessage("Message content cannot be empty");
    }

    [Fact]
    public void UpdateContent_WithContentExceedingMaxLength_ShouldThrowDomainException()
    {
        // Arrange
        var message = Message.Create(Guid.NewGuid(), "Original");
        var longContent = new string('a', 10001);

        // Act & Assert
        var act = () => message.UpdateContent(longContent);
        act.Should().Throw<DomainException>()
            .WithMessage("Message content exceeds maximum length");
    }

    [Theory]
    [InlineData("normal content")]
    [InlineData("a")]
    [InlineData("Content with special chars: !@#$%^&*()")]
    public void UpdateContent_WithValidContent_ShouldTrimWhitespace(string content)
    {
        // Arrange
        var message = Message.Create(Guid.NewGuid(), "Original");
        var expected = content.Trim();

        // Act
        message.UpdateContent($"  {content}  ");

        // Assert
        message.Content.Should().Be(expected);
    }

    [Theory]
    [InlineData(MessageType.Text, "Text")]
    [InlineData(MessageType.Image, "Image")]
    [InlineData(MessageType.System, "System")]
    [InlineData(MessageType.Notification, "Notification")]
    public void MessageType_ShouldHaveCorrectStringRepresentation(MessageType type, string expected)
    {
        // Act
        var stringValue = type.ToString();

        // Assert
        stringValue.Should().Be(expected);
    }
}
