# C# REST API + WebSocket — Architecture & Pattern Document

## Overview

This document defines the architecture, design patterns, and structural conventions
for the C# REST API and WebSocket service required by the VisionTech Tech Lead
assignment.

---

## 1. Architecture: Clean Architecture (Onion / Hexagonal)

### Why Clean Architecture?

| Concern                  | Solution                                    |
|--------------------------|---------------------------------------------|
| Separation of concerns   | 4 distinct layers with explicit boundaries  |
| Testability              | Business logic fully isolated from frameworks |
| Maintainability          | Changes in outer layers don't ripple inward |
| Scalability              | Each layer can evolve independently         |
| Dependency Inversion     | Inner layers define abstractions            |

### Layer Diagram

```
┌─────────────────────────────────────────────────────────┐
│                    Presentation (API)                     │
│  ┌──────────────┐  ┌─────────────────┐  ┌────────────┐  │
│  │  Controllers │  │ WebSocket Hub   │  │ Middleware │  │
│  └──────────────┘  └─────────────────┘  └────────────┘  │
└──────────────────────────▲────────────────────────────────┘
                           │  depends on (interface)
┌──────────────────────────▼────────────────────────────────┐
│                    Application Layer                       │
│  ┌──────────────┐  ┌─────────────────┐  ┌────────────┐  │
│  │   Services   │  │    DTOs         │  │  Commands  │  │
│  └──────────────┘  └─────────────────┘  └────────────┘  │
└──────────────────────────▲────────────────────────────────┘
                           │  depends on (interface)
┌──────────────────────────▼────────────────────────────────┐
│                     Domain Layer                           │
│  ┌──────────────┐  ┌─────────────────┐  ┌────────────┐  │
│  │  Entities    │  │  Interfaces     │  │ Exceptions │  │
│  └──────────────┘  └─────────────────┘  └────────────┘  │
└──────────────────────────▲────────────────────────────────┘
                           │  depends on (interface)
┌──────────────────────────▼────────────────────────────────┐
│                 Infrastructure Layer                       │
│  ┌──────────────┐  ┌─────────────────┐  ┌────────────┐  │
│  │Repositories  │  │   Data          │  │ Extensions │  │
│  └──────────────┘  └─────────────────┘  └────────────┘  │
└───────────────────────────────────────────────────────────┘
```

---

## 2. Design Patterns

### 2.1 Repository Pattern
```csharp
// Domain
public interface IMessageRepository
{
    Task<Message> GetByIdAsync(Guid id);
    Task<IEnumerable<Message>> GetRecentAsync(int limit);
    Task<Message> CreateAsync(Message message);
}

// Infrastructure
public class MessageRepository : IMessageRepository
{
    private readonly AppDbContext _context;
    // Implementation...
}
```

### 2.2 Service / Use Case Pattern
```csharp
// Application
public interface IMessageService
{
    Task<MessageDto> CreateMessageAsync(CreateMessageRequest request);
    Task<IEnumerable<MessageDto>> GetRecentMessagesAsync(int limit);
}

public class MessageService : IMessageService
{
    private readonly IMessageRepository _repository;
    // Business logic...
}
```

### 2.3 CQRS (Lightweight)
- **Commands**: Write operations (create, update, delete)
- **Queries**: Read operations (get, list)
- Separate DTOs for input/output
- Mediator pattern via MediatR

### 2.4 Result Pattern (Error Handling)
```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T Data { get; }
    public string Error { get; }
    public static Result<T> Success(T data) => new(true, data, null);
    public static Result<T> Failure(string error) => new(false, default, error);
}
```

### 2.5 WebSocket Observable Pattern
```csharp
public interface IWebSocketClient
{
    Task SendMessageAsync(string message);
    Task ConnectAsync(string url);
    Task DisconnectAsync();
}
```

---

## 3. Cross-Cutting Concerns

### 3.1 Error Handling
- **Global Exception Handler Middleware**
- **Custom Exception Types**:
  - `NotFoundException`
  - `BadRequestException`
  - `ValidationException`
  - `UnauthorizedAccessException`
  - `WebSocketException`

### 3.2 Logging
- **Serilog** with structured JSON output
- Log levels: Debug, Info, Warning, Error, Fatal
- Include correlation IDs for tracing

### 3.3 Validation
- **FluentValidation** for all DTOs
- Custom validators for business rules

### 3.4 Configuration
- **appsettings.json** for default values
- **Environment variables** for sensitive data
- Strongly-typed configuration via `IOptions<T>`

### 3.5 Security
- HTTPS enforcement
- JWT Bearer authentication
- CORS policy
- Rate limiting (AspNetCoreRateLimit)

---

## 4. Folder Structure

```
csharp-api/
├── src/
│   ├── VisionTech.Api/                      # Presentation Layer
│   │   ├── Controllers/
│   │   │   ├── HealthController.cs
│   │   │   ├── MessagesController.cs
│   │   │   └── WebSocketController.cs
│   │   ├── Middleware/
│   │   │   ├── ExceptionHandlerMiddleware.cs
│   │   │   ├── RequestLoggingMiddleware.cs
│   │   │   └── CorrelationIdMiddleware.cs
│   │   ├── Filters/
│   │   │   ├── ValidationFilter.cs
│   │   │   └── TimingFilter.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   └── Dockerfile
│   ├── VisionTech.Application/              # Application Layer
│   │   ├── Services/
│   │   │   ├── Messages/
│   │   │   │   ├── IMessageService.cs
│   │   │   │   ├── MessageService.cs
│   │   │   │   └── MessageServiceExtensions.cs
│   │   │   └── WebSocket/
│   │   │       ├── IWebSocketService.cs
│   │   │       └── WebSocketService.cs
│   │   ├── DTOs/
│   │   │   ├── MessageDto.cs
│   │   │   ├── CreateMessageRequest.cs
│   │   │   └── WebSocketMessageDto.cs
│   │   ├── Commands/
│   │   │   └── CreateMessageCommand.cs
│   │   ├── Queries/
│   │   │   └── GetMessagesQuery.cs
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs
│   ├── VisionTech.Domain/                   # Domain Layer
│   │   ├── Entities/
│   │   │   ├── Message.cs
│   │   │   ├── User.cs
│   │   │   └── WebSocketConnection.cs
│   │   ├── Interfaces/
│   │   │   ├── IMessageRepository.cs
│   │   │   ├── IUserRepository.cs
│   │   │   └── IWebSocketRepository.cs
│   │   ├── Enums/
│   │   │   └── MessageType.cs
│   │   └── Exceptions/
│   │       ├── NotFoundException.cs
│   │       ├── BadRequestException.cs
│   │       └── ValidationException.cs
│   └── VisionTech.Infrastructure/          # Infrastructure Layer
│       ├── Repositories/
│       │   ├── MessageRepository.cs
│       │   ├── UserRepository.cs
│       │   └── WebSocketRepository.cs
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── Configurations/
│       │       ├── MessageConfiguration.cs
│       │       └── UserConfiguration.cs
│       ├── WebSocket/
│       │   ├── WebSocketMiddleware.cs
│   │       └── WebSocketManager.cs
│       └── Extensions/
│           └── DbContextExtensions.cs
├── tests/
│   ├── VisionTech.UnitTests/
│   │   ├── Services/
│   │   │   └── MessageServiceTests.cs
│   │   ├── Entities/
│   │   │   └── MessageTests.cs
│   │   └── Exceptions/
│   │       └── CustomExceptionTests.cs
│   ├── VisionTech.IntegrationTests/
│   │   ├── Controllers/
│   │   │   └── MessagesControllerTests.cs
│   │   ├── Services/
│   │   │   └── WebSocketServiceTests.cs
│   │   └── Data/
│   │       └── AppDbContextTests.cs
│   └── VisionTech.Api.IntegrationTests/
│       ├── HealthEndpointTests.cs
│       └── WebSocketEndpointTests.cs
├── docker-compose.yml
├── VisionTech.sln
└── README.md
```

---

## 5. Technical Stack

| Component       | Technology                    |
|-----------------|-------------------------------|
| Language        | C# 12 / .NET 8                |
| Framework       | ASP.NET Core 8                |
| Database        | PostgreSQL 17                 |
| ORM             | Entity Framework Core 8       |
| WebSocket       | ASP.NET Core WebSocket        |
| Validation      | FluentValidation              |
| Testing         | xUnit, Moq, FluentAssertions  |
| Logging         | Serilog                       |
| Containerization| Docker (mcr.microsoft.com/dotnet/aspnet:8.0) |

---

## 6. Testing Strategy

### 6.1 Unit Tests (90%+ coverage target)
- All service classes with mocked repositories
- All domain entities and business rules
- All custom exceptions
- All validators

### 6.2 Integration Tests
- Database integration (real PostgreSQL via Testcontainers)
- API endpoint testing (full HTTP pipeline)
- WebSocket connection testing

### 6.3 E2E Tests
- Complete REST API flow testing
- WebSocket message flow testing

### 6.4 Tools
- **xUnit** — test framework
- **Moq** — mocking framework
- **FluentAssertions** — fluent assertion syntax
- **Testcontainers** — integration testing with real containers
- **Respawn** — intelligent database reset between tests
- **MediatR** — for CQRS pattern

---

## 7. API Endpoints

### REST API

| Method | Endpoint      | Description               | Auth Required |
|--------|---------------|---------------------------|---------------|
| GET    | /api/health   | Health check              | No            |
| GET    | /api/messages | Get recent messages       | No            |
| POST   | /api/messages | Create a new message      | No            |
| GET    | /api/messages/{id} | Get message by ID  | No            |
| DELETE | /api/messages/{id} | Delete a message     | No            |

### WebSocket

| Path     | Description                        |
|----------|------------------------------------|
| /ws      | Real-time messages broadcast       |

---

## 8. Error Response Format

```json
{
  "timestamp": "2024-01-01T12:00:00Z",
  "status": 400,
  "error": "Bad Request",
  "message": "Validation failed",
  "traceId": "00-abc123-def456-ghi789-0000000000000000-0000000000000000"
}
```

---

## 9. Deployment

### Docker Configuration
- Multi-stage build (build + runtime)
- Non-root user
- Health check endpoint
- Environment-based configuration
- Port configurable via environment variable

### docker-compose.yml (root level)
- PostgreSQL 17.8 container
- C# API container
- Network isolation (backend-net, db-net)
- Volume persistence for database
- Resource limits

---

## 10. Quality Gates

| Check              | Target          | Tool            |
|--------------------|-----------------|-----------------|
| Test Coverage      | >= 90%          | Coverlet        |
| Linting            | No issues       | SonarAnalyzer   |
| Security Scan      | 0 critical      | dotnet retune   |
| Docker build       | Success         | docker build    |
| API Response Time  | < 200ms p95     | artillery       |

---

## 11. Polishing Guidelines

- ✅ Consistent naming conventions (PascalCase for C#)
- ✅ XML documentation comments on all public members
- ✅ Async/await throughout (no `.Result` or `.Wait()`)
- ✅ CancellationToken support on all async operations
- ✅ Proper disposal of resources (using statements)
- ✅ Meaningful exception messages
- ✅ No hardcoded strings or magic numbers
- ✅ Configuration validation at startup
- ✅ Health checks for all external dependencies
- ✅ OpenAPI/Swagger documentation
