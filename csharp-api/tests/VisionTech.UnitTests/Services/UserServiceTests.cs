using FluentAssertions;
using Moq;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Exceptions;
using VisionTech.Domain.Interfaces;
using Xunit;

namespace VisionTech.UnitTests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly IUserService _userService;

    public UserServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _userService = new UserService(_mockUserRepository.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnUserDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser", "test@example.com");
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetByIdAsync(userId);

        // Assert
        result.Should().NotBeNull();
        result!.Username.Should().Be("testuser");
        result.Email.Should().Be("test@example.com");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetByIdAsync(userId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldReturnUserDto()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "newuser",
            Email = "newuser@example.com",
            FirstName = "New",
            LastName = "User"
        };

        _mockUserRepository.Setup(repo => repo.GetByUsernameAsync("newuser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _mockUserRepository.Setup(repo => repo.GetByEmailAsync("newuser@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _mockUserRepository.Setup(repo => repo.CreateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns<User, CancellationToken>((user, ct) => Task.FromResult(user));

        // Act
        var result = await _userService.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Username.Should().Be("newuser");
        result.Email.Should().Be("newuser@example.com");
        result.FirstName.Should().Be("New");
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateUsername_ShouldThrowDomainValidationException()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "existinguser",
            Email = "new@example.com"
        };

        _mockUserRepository.Setup(repo => repo.GetByUsernameAsync("existinguser", It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Create("existinguser", "existing@example.com"));

        // Act & Assert
        Func<Task> act = async () => await _userService.CreateAsync(request);
        await act.Should().ThrowAsync<DomainValidationException>()
            .WithMessage("Username 'existinguser' is already taken");
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateEmail_ShouldThrowDomainValidationException()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            Username = "newuser",
            Email = "existing@example.com"
        };

        _mockUserRepository.Setup(repo => repo.GetByUsernameAsync("newuser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _mockUserRepository.Setup(repo => repo.GetByEmailAsync("existing@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(User.Create("existinguser", "existing@example.com"));

        // Act & Assert
        Func<Task> act = async () => await _userService.CreateAsync(request);
        await act.Should().ThrowAsync<DomainValidationException>()
            .WithMessage("Email 'existing@example.com' is already registered");
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser", "test@example.com");
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _mockUserRepository.Setup(repo => repo.UpdateAsync(user, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.DeleteAsync(userId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _mockUserRepository.Setup(repo => repo.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.DeleteAsync(userId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUsers()
    {
        // Arrange
        var users = new[]
        {
            User.Create("user1", "user1@example.com"),
            User.Create("user2", "user2@example.com")
        };

        _mockUserRepository.Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _userService.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }
}

// Required for DomainValidationException which is defined in MessageService
public class DomainValidationException : DomainException
{
    public DomainValidationException(string message) : base(message)
    {
    }
}
