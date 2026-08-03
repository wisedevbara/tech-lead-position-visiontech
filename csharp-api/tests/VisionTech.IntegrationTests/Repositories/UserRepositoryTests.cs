using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Interfaces;
using VisionTech.Infrastructure.Data;
using VisionTech.Infrastructure.Repositories;
using Xunit;

namespace VisionTech.IntegrationTests.Repositories;

public class UserRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;
    private readonly AppDbContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _repository = new UserRepository(_context);
    }

    [Fact]
    public async Task GetByUsernameAsync_WithValidUsername_ShouldReturnUser()
    {
        // Arrange
        var user = User.Create("integrationuser", "integration@example.com", "Integration", "Test");
        await _repository.CreateAsync(user);

        // Act
        var result = await _repository.GetByUsernameAsync("integrationuser");

        // Assert
        result.Should().NotBeNull();
        result!.Username.Should().Be("integrationuser");
        result.Email.Should().Be("integration@example.com");
    }

    [Fact]
    public async Task GetByEmailAsync_WithValidEmail_ShouldReturnUser()
    {
        // Arrange
        var user = User.Create("emailuser", "emailuser@example.com");
        await _repository.CreateAsync(user);

        // Act
        var result = await _repository.GetByEmailAsync("emailuser@example.com");

        // Assert
        result.Should().NotBeNull();
        result!.Username.Should().Be("emailuser");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUsers()
    {
        // Arrange
        await _repository.CreateAsync(User.Create("user1", "user1@example.com"));
        await _repository.CreateAsync(User.Create("user2", "user2@example.com"));

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }
}
