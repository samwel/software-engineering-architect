# API Controllers

A controller-based ASP.NET Core Web API for customer records. It uses
ASP.NET Core Identity, short-lived JWT bearer tokens, EF Core with SQLite,
repository and service layers, centralized Problem Details responses, and an
interactive OpenAPI reference.

## Requirements

- .NET SDK 11

## Configure local secrets

The JWT signing key and optional bootstrap administrator credentials must stay
outside source control. From the repository root, initialize user secrets and
set a random signing key of at least 32 UTF-8 bytes:

```powershell
dotnet user-secrets init --project .\src\ApiControllers.Api\ApiControllers.Api.csproj
dotnet user-secrets set "Jwt:SigningKey" "replace-with-a-random-secret-at-least-32-bytes-long" --project .\src\ApiControllers.Api\ApiControllers.Api.csproj
```

To create an administrator on startup, also set both values:

```powershell
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project .\src\ApiControllers.Api\ApiControllers.Api.csproj
dotnet user-secrets set "BootstrapAdmin:Password" "replace-with-a-unique-strong-password" --project .\src\ApiControllers.Api\ApiControllers.Api.csproj
```

The bootstrap account is assigned the `Admin` role. Never place signing keys or
passwords in `appsettings*.json`, source control, or client-side code.

## Run

```powershell
dotnet restore .\src\ApiControllers.Api\ApiControllers.Api.csproj
dotnet run --project .\src\ApiControllers.Api\ApiControllers.Api.csproj
```

In Development, database migrations and the `Admin`, `Staff`, and `Customer`
roles are applied at startup. The local SQLite database is created alongside
the project and is ignored by Git.

Outside Development, apply migrations as a deployment step before starting the
API. Role initialization still runs at startup once the database schema exists.
Set `Database__ApplyMigrationsOnStartup=true` only for a single-instance
deployment where startup migrations are intentional.

In Development, open:

- Interactive API documentation: `http://localhost:5240/swagger`
- OpenAPI JSON: `http://localhost:5240/openapi/v1.json`
- Health check: `http://localhost:5240/api/health`

The documentation UI and OpenAPI document are disabled outside Development.
Production deployments should terminate HTTPS and provide the JWT signing key
through a secret manager or environment variable (`Jwt__SigningKey`).

## Endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Anonymous; creates a `Customer` account |
| POST | `/api/auth/login` | Anonymous; returns a 15-minute bearer token |
| GET | `/api/auth/me` | Authenticated |
| GET | `/api/customers` | Customer sees own record; Staff/Admin see all |
| GET | `/api/customers/{id}` | Customer sees own record; Staff/Admin see all |
| POST | `/api/customers` | Customer creates own record; Admin may choose owner |
| PUT | `/api/customers/{id}` | Owner, Staff, or Admin; only Admin may transfer owner |
| DELETE | `/api/customers/{id}` | Admin only |
| GET | `/api/admin/users` | Admin only |
| GET | `/api/admin/users/{userId}` | Admin only |
| POST | `/api/admin/users/{userId}/roles` | Admin only; adds Admin, Staff, or Customer |
| GET | `/api/health` | Anonymous |

Authentication endpoints are limited to 10 requests per IP address per minute.
Passwords are hashed by ASP.NET Core Identity, require at least 12 characters
with upper/lowercase letters and a digit, and repeated failed logins trigger a
15-minute lockout. Customer ownership is enforced in both authorization
policies and the service layer; a customer cannot access another customer's
record by changing an ID.

The API uses stateless, short-lived access tokens and does not issue refresh
tokens. A client must log in again after its token expires.

## Project layout

- `Controllers/`: auth, customer, admin, and health endpoints
- `Models/Contracts/`: validated request and response DTOs
- `Repositories/`: EF Core persistence abstraction
- `Services/`: account, customer, and administration logic
- `Data/`: Identity/EF Core context and startup migrations/role initialization
- `Security/`: JWT, Identity, and authorization policy setup
- `Middleware/`: Problem Details exception handling and security headers
- `OpenApi/`: bearer authentication scheme documentation

## Manual API requests

Use `src/ApiControllers.Api/ApiControllers.Api.http` in VS Code with the REST
Client extension. It contains examples for each endpoint, including login,
validation, authorization, and not-found cases.

## Production notes

Before deploying, use a managed database and secret store, configure real
frontend origins, enforce HTTPS, add email verification and account recovery,
and define an operational key-rotation/compromise response. Use a migration
deployment step instead of concurrent startup migrations when running multiple
application instances. Apply production migrations with
`dotnet ef database update --project .\src\ApiControllers.Api\ApiControllers.Api.csproj`.
