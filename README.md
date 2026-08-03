# VisionTech Tech Lead Assignment

> **Test project** — built to demonstrate skills and alignment for the
> **Tech Lead position at VisionTech** (fullstack development, container
> orchestration, REST + WebSocket APIs, and clean architecture).

Complete Docker-based fullstack monorepo for the Tech Lead position at VisionTech:
Express.js REST API, Vue.js + Ant Design Vue dashboard, and a .NET 8 Clean
Architecture REST API + WebSocket service — all orchestrated with Docker Compose,
fronted by an Nginx API gateway.

This repository is the **assignment deliverable**. Per the brief, the solution
incorporates the **best practices** applied during development ("Candidate can
include any best practices they have in the solution upon completion") — see
[Best Practices](#best-practices-implemented) below. A **review session will be
arranged** for the candidate to walk through and explain the solution, and the
demo runs on a **Unix-based operating system** (Linux / WSL2 + Docker) — the
environment this stack was built and verified on.

## Best Practices Implemented

**Security**
- Passwords hashed with scrypt; JWT (HS256, 45-minute expiry) + refresh tokens; CORS restricted to known origins.
- No secrets in the repository: `.env` is git-ignored, only `.env.example` is tracked.
- Backend container runs as a non-root user (`USER appuser`); authentication errors are logged and surfaced (no silent success).
- Auth runtime hardened: DB connection via `KNEXFILE_PG` connection string, Keyv refresh-token keys normalized to strings (fixes numeric-id crash on login).

**Reliability & Operations**
- Docker Compose with `restart: unless-stopped`, healthchecks on every service, and `depends_on: service_healthy` startup ordering.
- Network segmentation: `frontend-net`, `backend-net`, `db-net` — each tier can only reach the services it needs.
- Structured JSON logs and health endpoints (`/api/healthcheck` backend, `/api/health` C#).

**Data & Portability**
- Versioned DB migrations + seed run automatically from the backend entrypoint (knex).
- Fresh deployments bootstrap the C# tables via the postgres `docker-entrypoint-initdb.d` mount.
- Database backup exports included in-repo (`db-backup/`) with documented restore steps.
- Portable across Unix environments: Linux or WSL2 + Docker — no host toolchain required (Node/.NET/Postgres all run inside containers).

**API Design & Testing**
- Clean Architecture (.NET 8): Domain / Application / Infrastructure / Api layers; REST + WebSocket.
- OpenAPI/Swagger available for the backend API (`/api/docs`).
- Test suites: C# xUnit unit, integration, and API-integration test projects; frontend test setup.

## Architecture

```
                         ┌─────────────────────────────────────────────┐
   Browser ──► :80 ──────┤              nginx (gateway)                │
                         │  /api/*        → backend:3000               │
                         │  /             → frontend:80 (internal)     │
                         │  /csharp-api/* → csharp-api:8080 (internal) │
                         └─────────────────────────────────────────────┘
                              │                │               │
                   ┌──────────▼───────┐  ┌─────▼─────────┐  ┌─▼──────────────┐
                   │ frontend (Vue3)  │  │ csharp-api    │  │  backend (Node)│
                   │  Ant Design Vue  │  │  .NET 8 API   │  │  Express.js    │
                   │  published 8090  │  │  published 8091│  │  published 3000│
                   └──────────────────┘  └───────┬───────┘  └───┬───────────┘
                                                 │              │
                                     ┌───────────▼──────────────▼──┐
                                     │   postgres:17.8  (db)       │
                                     │   redis:8.6-alpine (cache)  │
                                     └─────────────────────────────┘
```

| Service    | Image                            | Published Port | Healthcheck |
|------------|----------------------------------|----------------|-------------|
| nginx      | nginx:1.27-alpine                | 80, 443        | —           |
| frontend   | visiontech-tech-lead-frontend    | 8090           | HTTP /      |
| backend    | visiontech-tech-lead-backend     | 3000           | /api/healthcheck |
| csharp-api | visiontech-tech-lead-csharp-api  | 8091           | /api/health   |
| postgres   | postgres:17.8                    | 5432           | pg_isready  |
| redis      | redis:8.6-alpine                 | 6379           | redis-cli ping |

Networks: `frontend-net`, `backend-net`, `db-net` (defense-in-depth: each tier
only reaches the services it needs).

## Quick Start

### Prerequisites
- Docker Engine 24+ / Docker Desktop with WSL 2 (Windows)
- Git

### Run
```bash
git clone https://github.com/wisedevbara/tech-lead-position-visiontech
cd tech-lead-position-visiontech
cp .env.example .env

docker compose up -d --build
```

Migrations + seed run **automatically** from the backend entrypoint
(`knex migrate:latest` then `knex seed:run`) — no manual step needed.

### Access
| App          | URL                                |
|--------------|------------------------------------|
| Dashboard    | http://localhost:8090              |
| Backend API  | http://localhost:3000/api          |
| Swagger      | http://localhost:3000/api/docs     |
| C# API       | http://localhost:8091              |
| C# Swagger   | http://localhost:8091/swagger      |
| API Gateway  | http://localhost                   |

### Credentials (seed users)
| Username / Email | Password | Roles            |
|------------------|----------|------------------|
| `test`           | `test`   | TestGroup        |
| `ais-one`        | (seed)   | TestGithub       |
| `aaronjxz`       | (seed)   | TestGmail, TestGroup |

Login accepts `{"email": "test", "password": "test"}` or
`{"username": "test", "password": "test"}` and returns
`{ access_token, refresh_token, user_meta }`.

## Key Endpoints

```bash
# Login (returns JWT access + refresh tokens)
curl -s -X POST http://localhost:3000/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"test","password":"test"}'

# Healthchecks
curl -s http://localhost:3000/api/healthcheck
curl -s http://localhost:8091/api/health
curl -s http://localhost:8091/api/messages
curl -s -o /dev/null -w '%{http_code}\n' http://localhost/            # → 200
curl -s -o /dev/null -w '%{http_code}\n' http://localhost/api/docs    # → 200
```

> The C# API keeps its own `app_users`, `messages` and `websocket_connections`
> tables (Guid-keyed) in the same PostgreSQL database. The backend Express
> auth store owns the `users` table (integer id + scrypt hash). Since the C#
> repo has no EF migrations, the schema is created from
> `scripts/csharp-api-schema.sql` — auto-applied on a fresh database via the
> postgres `docker-entrypoint-initdb.d` mount, or manually on an existing DB:
> ```bash
> docker exec -i visiontech-postgres psql -U visiontech -d visiontech_db \
>   < scripts/csharp-api-schema.sql
> ```

## Environment Notes (WSL / Hermes)

- The local **Hermes agent gateway** occupies host ports 8080–8082, so the
  frontend and C# API are published on **8090 / 8091** instead of the template
  defaults 8080 / 8081. CORS + JWT `aud` are configured accordingly
  (`http://localhost:8090`).
- Verify container services from inside the container when host ports collide:
  `docker exec visiontech-backend wget -qO- http://localhost:3000/api/healthcheck`.

## Database Backup & Restore

Exports live in `db-backup/`:
- `db-backup/visiontech_db.dump` — custom-format `pg_dump` (recommended)
- `db-backup/visiontech_db.sql`  — plain SQL dump

### Restore (custom format)
```bash
docker exec -i visiontech-postgres pg_restore -U visiontech -d visiontech_db \
  --clean --if-exists < db-backup/visiontech_db.dump
```

### Restore (plain SQL)
```bash
docker exec -i visiontech-postgres psql -U visiontech -d visiontech_db \
  < db-backup/visiontech_db.sql
```

### Re-export after schema changes
```bash
mkdir -p db-backup
docker exec visiontech-postgres pg_dump -U visiontech -d visiontech_db \
  -F c -f /tmp/visiontech_db.dump
docker cp visiontech-postgres:/tmp/visiontech_db.dump db-backup/visiontech_db.dump
```

## Documentation

- [C# Architecture](csharp-api/docs/ARCHITECTURE.md)
- [Backend](backend/README.md)
- [Frontend](frontend/README.md)
- [Database deployment scripts](backend/scripts/dbdeploy/READMD.md)

## Testing

```bash
# C#
cd csharp-api
dotnet test tests/VisionTech.UnitTests/
dotnet test tests/VisionTech.IntegrationTests/
dotnet test tests/VisionTech.Api.IntegrationTests/

# Frontend
cd frontend
npm test
```

## Deployment

```bash
# Rebuild + restart everything
docker compose up -d --build

# Tear down (keep volumes)
docker compose down

# Tear down including volumes (destructive)
docker compose down -v
```

For production, move to Docker Swarm / Kubernetes and rotate all secrets in
`.env` (especially `JWT_SECRET` and `POSTGRES_PASSWORD`).

## License

MIT
