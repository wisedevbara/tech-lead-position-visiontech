using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Interfaces;
using VisionTech.Infrastructure.Data;
using VisionTech.Infrastructure.Repositories;
using Xunit;

namespace VisionTech.IntegrationTests.Repositories;

public class MessageRepositoryTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;
    private readonly AppDbContext _context;
    private readonly MessageRepository _repository;

    public MessageRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _repository = new MessageRepository(_context);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser", "test@example.com");
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var message = Message.Create(userId, "Test message", MessageType.Text);
        await _repository.CreateAsync(message);

        // Act
        var result = await _repository.GetByIdAsync(message.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Content.Should().Be("Test message");
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser2", "test2@example.com");
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var message = Message.Create(userId, "New message", MessageType.Image);

        // Act
        var result = await _repository.CreateAsync(message);

        // Assert
        result.Id.Should().NotBeEmpty();
        
        var savedMessage = await _repository.GetByIdAsync(result.Id);
        savedMessage.Should().NotBeNull();
        savedMessage!.Type.Should().Be(MessageType.Image);
    }

    [Fact]
    public async Task DeleteAsync_WithValidId_ShouldRemoveMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = User.Create("testuser3", "test3@example.com");
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var message = await _repository.CreateAsync(Message.Create(userId, "To be deleted"));

        // Act
        await _repository.DeleteAsync(message.Id);
        var result = await _repository.GetByIdAsync(message.Id);

        // Assert
        result.Should().BeNull();
    }
}
