# ASP.NET Core + React Customer project

This local-learning project contains an ASP.NET Core Web API, a React/Vite
client, ASP.NET Core Identity, role-based authorization, and SQLite storage.

## Requirements

- .NET SDK 11.0
- Node.js LTS (includes npm)

## Run the project

Start the API in one terminal from the project root:

```powershell
dotnet run --project server\FullStack.Api
```

Start the React client in a second terminal:

```powershell
cd client
npm.cmd install
npm.cmd run dev
```

Open the local URL printed by Vite (usually `http://localhost:5173`). The Vite
development server forwards `/api` requests to the API at
`http://localhost:5201`.

If Node.js was installed while VS Code was open, restart VS Code to refresh
PATH. In PowerShell, use `npm.cmd` if script execution blocks `npm.ps1`.

The development API creates `server\FullStack.Api\customers.db` on first run.

## Sign in

1. Use **Create Customer account** to register; new accounts receive only the
  `Customer` role.
2. Sign in. Identity returns a protected bearer access token, and the React app
  sends it in the `Authorization: Bearer ...` header.
3. The access token is kept in React memory only; signing out or reloading
  discards it.

ASP.NET Core Identity's bearer tokens in this sample are protected tokens, not
JWTs. The API validates them; the React client does not decide a user's role.

## Roles and customer access

- `Customer`: create one customer record and read/update only their own record.
- `Staff`: read and update all customer records, but cannot create or delete
  records or transfer ownership.
- `Admin`: manage all records, delete records, and assign roles.

The API enforces these rules. Hiding UI controls is not treated as
authorization. Customers cannot choose an owner ID when creating or editing
their own record.

To create a local bootstrap administrator, store credentials outside source
control with .NET user secrets:

```powershell
dotnet user-secrets init --project server\FullStack.Api
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project server\FullStack.Api
dotnet user-secrets set "BootstrapAdmin:Password" "Use-A-Unique-Strong-Password" --project server\FullStack.Api
```

Restart the API after setting these values. The configured account is assigned
the `Admin` role. Admins can view user IDs at `GET /api/admin/users` and assign
roles with `PUT /api/admin/users/{userId}/roles/{role}`. Only `Admin`, `Staff`,
and `Customer` are accepted.

## Security notes

- This is a local learning sample. Before production, use HTTPS, database
 migrations, email verification, rate limiting, operational monitoring, and a
 managed OIDC provider such as Microsoft Entra ID or Auth0.
- Do not put credentials, token-signing secrets, or admin passwords in React,
 checked-in configuration, or source control.
- Identity tokens are bearer credentials: keep them private and send them only
 over HTTPS outside local development.
- SQLite initialization uses `EnsureCreated` in Development only; use EF Core
 migrations and an appropriate managed database for deployment.

## Build the React app

```powershell
cd client
npm.cmd run build
```

## Standalone controller-based API

The separate `api-controllers` project is a controller-based Customers API with
repository and service layers, JWT authentication, EF Core, and Scalar API
documentation. It complements the full-stack sample above; it does not replace
`server\FullStack.Api`.

See [api-controllers/README.md](api-controllers/README.md) for setup and
security configuration. To run it from the repository root:

```powershell
dotnet run --project api-controllers\src\ApiControllers.Api
```

## Standalone Azure AI chat demo

The [standalone Azure AI chat project](azure-ai-chat/AzureAiChat.Api/README.md)
is a small Azure OpenAI app. It keeps the Azure API key on the server and does
not require the React customer app. See the [app setup guide](azure-ai-chat/README.md).
