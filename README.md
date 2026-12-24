# ghlearning-three-layer-sample

[![.NET](https://github.com/gordon-hung/ghlearning-three-layer-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-three-layer-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-three-layer-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-three-layer-sample)

**English** | [繁體中文](README.zh-TW.md)

A user-management Web API organised as a classic **three-layer architecture**: presentation, business logic and data access. The three-layer model is a logical design framework - the layers do not have to map to different physical machines; the physical topology can change with the system's needs.

## Projects

### 1. ApiService - presentation layer
`GHLearning.ThreeLayerSample.ApiService` handles API requests from clients and returns the results.
- Receives HTTP requests (GET, POST, PATCH ...) from web or mobile clients and forwards them to the service layer through MediatR.
- Validates requests and returns error or success messages.
- Formats the service layer's results as JSON.

### 2. Core - shared foundation
`GHLearning.ThreeLayerSample.Core` holds the shared interfaces and components that the other layers use.
- Defines interfaces such as `IUserRepository`, `IUserLogRepository`, `IPasswordHasher` and `IAesCryptography` for other layers to implement or consume.
- Provides cross-cutting helpers: BCrypt password hashing, AES-CBC encryption, sequential GUID and user ID generators, DI registration.

### 3. Migrations - database schema
`GHLearning.ThreeLayerSample.Migrations` manages schema changes with Entity Framework Core migrations.
- Generates migration scripts when the data model changes.
- Keeps the database schema consistent with the application's models.

### 4. Repository - data access layer
`GHLearning.ThreeLayerSample.Repository` implements the **Repository pattern** to separate data access from business logic.
- Implements `UserRepository` and `UserLogRepository` over EF Core (`SampleContext`, MySQL).
- Hides database details from the service layer and makes data access testable with mocks.
- Registered with Scrutor assembly scanning.

### 5. Service - business logic layer
`GHLearning.ThreeLayerSample.Service` contains the business logic as MediatR request handlers (`UserAddRequestHandler`, `UserGetRequestHandler`, `UserUpdateNickNameRequestHandler`).
- Implements validation, calculations and business flows.
- Calls the repository layer to read and update data.
- Returns results to ApiService.

### Summary
- **ApiService** handles client requests, calls business logic and returns results.
- **Core** defines shared interfaces and services for the other layers.
- **Migrations** keeps the database schema in step with the model.
- **Repository** implements database operations.
- **Service** implements business logic and calls the repository layer.

## Endpoints

Routes are lowercase (`LowercaseUrls = true`).

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/users` | Create a user |
| `GET` | `/api/users/{account}` | Get a user |
| `PATCH` | `/api/users/{account}/nickname` | Update a user's nickname |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and MySQL (connection string `MySql` in `appsettings.Development.json`).

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.ThreeLayerSample.ApiService
```

To create the sample users `gordon` and `andy` at startup, set a password for them in the `SeedUserPassword` environment variable. Without it no user is created; never commit the password.

No MySQL server is needed: the tests use the EF Core in-memory provider and substitutes.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
