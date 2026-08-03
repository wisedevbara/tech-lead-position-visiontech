using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using VisionTech.Application.DTOs;
using Xunit;

namespace VisionTech.Api.IntegrationTests;

public class HealthEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public HealthEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthEndpoint_ShouldReturnHealthyStatus()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();
        content.GetProperty("status").GetString().Should().Be("Healthy");
    }
}

public class UsersEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public UsersEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateUser_ReturnsCreatedUser()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateUserRequest
        {
            Username = "apitestuser",
            Email = "apitest@example.com",
            FirstName = "API",
            LastName = "Test"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdUser = await response.Content.ReadFromJsonAsync<UserDto>();
        createdUser.Should().NotBeNull();
        createdUser!.Username.Should().Be("apitestuser");
        createdUser.Email.Should().Be("apitest@example.com");
    }

    [Fact]
    public async Task GetUsers_ReturnsAllUsers()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var users = await response.Content.ReadFromJsonAsync<IEnumerable<UserDto>>();
        users.Should().NotBeNull();
    }
}

public class MessagesEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public MessagesEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateMessage_ReturnsCreatedMessage()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // First create a user
        var userResponse = await client.PostAsJsonAsync("/api/users", new CreateUserRequest
        {
            Username = "msgtestuser",
            Email = "msgtest@example.com"
        });
        
        var user = await userResponse.Content.ReadFromJsonAsync<UserDto>();
        user.Should().NotBeNull();

        var request = new CreateMessageRequest
        {
            UserId = user!.Id,
            Content = "Test message from API integration test",
            Type = "Text"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/messages", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdMessage = await response.Content.ReadFromJsonAsync<MessageDto>();
        createdMessage.Should().NotBeNull();
        createdMessage!.Content.Should().Be("Test message from API integration test");
    }

    [Fact]
    public async Task GetMessages_ReturnsRecentMessages()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/messages?limit=50");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var messages = await response.Content.ReadFromJsonAsync<IEnumerable<MessageDto>>();
        messages.Should().NotBeNull();
    }
}
