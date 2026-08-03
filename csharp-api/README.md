# VisionTech C# API

Clean Architecture implementation of a REST API and WebSocket service for the VisionTech Tech Lead assignment.

## Architecture

This project follows **Clean Architecture** (Onion/Hexagonal) pattern:

- **VisionTech.Domain** — Core business logic, entities, interfaces
- **VisionTech.Application** — Use cases, DTOs, services
- **VisionTech.Infrastructure** — Data access, repositories, external services
- **VisionTech.Api** — Presentation layer (controllers, middleware)

## Running with Docker

```bash
docker build -t visiontech-api .
docker run -p 8080:8080 \
  -e DB_CONNECTION_STRING="Host=postgres;Port=5432;Database=visiontech_db;Username=visiontech;Password=visiontech123" \
  visiontech-api
```

## API Endpoints

| Method | Endpoint        | Description             |
|--------|-----------------|-------------------------|
| GET    | /api/health     | Health check            |
| GET    | /api/users      | List all users          |
| GET    | /api/users/{id} | Get user by ID          |
| POST   | /api/users      | Create a new user       |
| PUT    | /api/users/{id} | Update a user           |
| DELETE | /api/users/{id} | Delete a user           |
| GET    | /api/messages   | Get recent messages     |
| GET    | /api/messages/{id} | Get message by ID   |
| POST   | /api/messages   | Create a new message    |
| PUT    | /api/messages/{id} | Update a message   |
| DELETE | /api/messages/{id} | Delete a message   |

## WebSocket

Connect to `ws://localhost:8080/ws` for real-time messaging.

## Testing

```bash
# Run unit tests
dotnet test tests/VisionTech.UnitTests/

# Run integration tests
dotnet test tests/VisionTech.IntegrationTests/

# Run API integration tests
dotnet test tests/VisionTech.Api.IntegrationTests/
```
