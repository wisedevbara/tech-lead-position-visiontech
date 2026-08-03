using FluentAssertions;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Exceptions;
using Xunit;

namespace VisionTech.UnitTests.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var firstName = "Test";
        var lastName = "User";

        // Act
        var user = User.Create(username, email, firstName, lastName);

        // Assert
        user.Username.Should().Be(username.ToLowerInvariant());
        user.Email.Should().Be(email.ToLowerInvariant());
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
        user.Status.Should().Be(UserStatus.Active);
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyUsername_ShouldThrowDomainException(string username)
    {
        // Arrange
        var email = "test@example.com";

        // Act & Assert
        var act = () => User.Create(username, email);
        act.Should().Throw<DomainException>()
            .WithMessage("Username cannot be empty");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyEmail_ShouldThrowDomainException(string email)
    {
        // Arrange
        var username = "testuser";

        // Act & Assert
        var act = () => User.Create(username, email);
        act.Should().Throw<DomainException>()
            .WithMessage("Email cannot be empty");
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("no-at-sign")]
    [InlineData("@nodomain")]
    public void Create_WithInvalidEmail_ShouldThrowDomainException(string email)
    {
        // Arrange
        var username = "testuser";

        // Act & Assert
        var act = () => User.Create(username, email);
        act.Should().Throw<DomainException>()
            .WithMessage("Invalid email format");
    }

    [Fact]
    public void Create_WithNullEmail_ShouldThrowDomainException()
    {
        // Arrange
        var username = "testuser";

        // Act & Assert
        var act = () => User.Create(username, null!);
        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("ABC", "abc")]
    [InlineData("AbC123", "abc123")]
    [InlineData("TEST_USER", "test_user")]
    public void Create_ShouldNormalizeUsernameToLower(string input, string expected)
    {
        // Act
        var user = User.Create(input, "test@example.com");

        // Assert
        user.Username.Should().Be(expected);
    }

    [Theory]
    [InlineData("TEST@EXAMPLE.COM", "test@example.com")]
    [InlineData("Test@Example.COM", "test@example.com")]
    public void Create_ShouldNormalizeEmailToLower(string input, string expected)
    {
        // Act
        var user = User.Create("testuser", input);

        // Assert
        user.Email.Should().Be(expected);
    }

    [Fact]
    public void UpdatePersonalInfo_WithValidData_ShouldUpdateProperties()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com");
        var firstName = "Updated";
        var lastName = "Name";
        var avatarUrl = "https://example.com/avatar.png";

        // Act
        user.UpdatePersonalInfo(firstName, lastName, avatarUrl);

        // Assert
        user.FirstName.Should().Be(firstName);
        user.LastName.Should().Be(lastName);
        user.AvatarUrl.Should().Be(avatarUrl);
        user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Activate_WhenPending_ShouldSetStatusToActive()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com");
        user.Status = UserStatus.Pending; // Simulate pending state

        // Act
        user.Activate();

        // Assert
        user.Status.Should().Be(UserStatus.Active);
    }

    [Fact]
    public void Suspend_WhenActive_ShouldSetStatusToSuspended()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com");

        // Act
        user.Suspend();

        // Assert
        user.Status.Should().Be(UserStatus.Suspended);
    }

    [Fact]
    public void Delete_WhenActive_ShouldSetStatusToDeletedAndDeletedAt()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com");

        // Act
        user.Delete();

        // Assert
        user.Status.Should().Be(UserStatus.Deleted);
        user.DeletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Activate_WhenDeleted_ShouldThrowDomainException()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com");
        user.Delete();

        // Act & Assert
        var act = () => user.Activate();
        act.Should().Throw<DomainException>()
            .WithMessage("Cannot activate a deleted user");
    }

    [Fact]
    public void Suspend_WhenDeleted_ShouldThrowDomainException()
    {
        // Arrange
        var user = User.Create("testuser", "test@example.com");
        user.Delete();

        // Act & Assert
        var act = () => user.Suspend();
        act.Should().Throw<DomainException>()
            .WithMessage("Cannot suspend a deleted user");
    }
}
