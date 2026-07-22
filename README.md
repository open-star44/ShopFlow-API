# ShopFlow API

ASP.NET Core **Clean Architecture** catalog & orders API — JWT auth, CQRS (MediatR), EF Core + SQLite, validation, health checks, Docker, and tests.

Built as a public portfolio project to demonstrate modern .NET backend skills.

---

## Features

| Area | Implementation |
|------|----------------|
| Architecture | Domain / Application / Infrastructure / Api |
| API style | Minimal APIs (`/api/v1/...`) |
| CQRS | MediatR commands & queries + FluentValidation pipeline |
| Persistence | EF Core + SQLite, fluent configurations, seed data |
| Auth | Register / login with BCrypt + JWT Bearer |
| Domain | Rich entities (`Product`, `Order`) with invariants |
| Ops | `/health`, OpenAPI + Scalar UI, Dockerfile, GitHub Actions |

## Quick start

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
cd shopflow-api
dotnet restore
dotnet run --project src/ShopFlow.Api
```

- API: `http://localhost:5296` (see `launchSettings.json`)
- Docs (Development): `/scalar/v1`
- Health: `/health`

### Demo credentials (seeded)

```text
Email:    demo@shopflow.dev
Password: Demo1234!
```

## Example flow

```bash
# Login
curl -s -X POST http://localhost:5296/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"demo@shopflow.dev\",\"password\":\"Demo1234!\"}"

# List products
curl -s http://localhost:5296/api/v1/products

# Create order (replace TOKEN and PRODUCT_ID)
curl -s -X POST http://localhost:5296/api/v1/orders \
  -H "Authorization: Bearer TOKEN" \
  -H "Content-Type: application/json" \
  -d "{\"items\":[{\"productId\":\"PRODUCT_ID\",\"quantity\":1}]}"
```

Also see `src/ShopFlow.Api/ShopFlow.Api.http`.

## API surface

| Method | Path | Auth | Description |
|--------|------|------|-------------|
| POST | `/api/v1/auth/register` | No | Create customer account |
| POST | `/api/v1/auth/login` | No | Get JWT |
| GET | `/api/v1/products` | No | List catalog |
| GET | `/api/v1/products/{id}` | No | Product details |
| POST | `/api/v1/products` | Yes | Create product |
| POST | `/api/v1/orders` | Yes | Place order (stock checked) |
| GET | `/api/v1/orders/me` | Yes | Current customer orders |
| GET | `/api/v1/orders/{id}` | Yes | Order details (owner only) |
| GET | `/health` | No | Health check |

## Solution layout

```text
src/
  ShopFlow.Domain/          # Entities, enums, domain rules
  ShopFlow.Application/     # CQRS handlers, DTOs, validators, ports
  ShopFlow.Infrastructure/  # EF Core, JWT, BCrypt, repositories
  ShopFlow.Api/             # Minimal API endpoints, DI composition
tests/
  ShopFlow.UnitTests/       # Domain unit tests
  ShopFlow.IntegrationTests/# WebApplicationFactory smoke tests
```

## Tests

```bash
dotnet test
```

## Docker

```bash
docker build -t shopflow-api .
docker run --rm -p 8080:8080 shopflow-api
```

## Configuration

`src/ShopFlow.Api/appsettings.json`:

- `ConnectionStrings:Default` — SQLite path
- `Jwt:Key` — change for any non-local environment

## License

MIT
