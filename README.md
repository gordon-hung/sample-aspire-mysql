# sample-aspire-mysql

[![Build & Test](https://github.com/gordon-hung/sample-aspire-mysql/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-mysql/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-aspire-mysql) [![codecov](https://codecov.io/gh/gordon-hung/sample-aspire-mysql/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-aspire-mysql) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-aspire-mysql&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-aspire-mysql) [![OSV-Scanner](https://github.com/gordon-hung/sample-aspire-mysql/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-mysql/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

A .NET Aspire sample that stores users in **MySQL** through the Aspire Pomelo MySQL Entity Framework Core integration (`Aspire.Pomelo.EntityFrameworkCore.MySql`). The integration registers the `DbContext` with connection pooling, retries, health checks, logging and telemetry. The Aspire app host starts a MySQL container, runs the EF Core migrations, seeds two users and then starts the Web API.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.MySql`, `Aspire.Pomelo.EntityFrameworkCore.MySql`)
- Entity Framework Core 9 with Pomelo.EntityFrameworkCore.MySql 9.0.0 (see the note below)
- MediatR 12.5.0 (the last Apache-2.0 release; MediatR 13+ requires a commercial licence)
- BCrypt.Net-Next for password hashing
- xUnit, NSubstitute, EF Core InMemory and `WebApplicationFactory`

> **Why EF Core 9?** Pomelo.EntityFrameworkCore.MySql 9.0.0 is the newest Pomelo release and only supports EF Core `[9.0.0, 9.0.999]`; `Aspire.Pomelo.EntityFrameworkCore.MySql` 17 depends on it. The EF Core packages therefore stay on the latest 9.0.x while the projects target .NET 11.

## Project structure

| Project | Responsibility |
|---|---|
| `SampleAspireMySQL.AppHost` | Aspire app host. Adds the `mysql` server and `mysqldb` database, then the migration, seeding and RESTful projects with `AddDotnetProject`. |
| `SampleAspireMySQL.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience, plus the Web API setup that the migration, seeding and RESTful apps have in common (controllers, Swagger, `InfoControllerBase`). |
| `SampleAspireMySQL.MigrationEntry` | `MySqlContext`, the `users` entity configuration and the EF Core migrations. |
| `SampleAspireMySQL.AppDataMigration` | Applies the migrations at startup. The app host starts seeding only after its `/health` answers, and RESTful only after seeding is healthy, so nothing runs against an unmigrated schema. |
| `SampleAspireMySQL.AppDataSeeding` | Seeds the users `gordon.hung` and `andy.lin` at startup. |
| `SampleAspireMySQL.AppRESTful` | Web API. `UsersController` sends MediatR requests. |
| `SampleAspireMySQL.Core` | Application layer: MediatR handlers and the repository, hasher and id generator abstractions. |
| `SampleAspireMySQL.Repositories` | EF Core `UserRepository`, BCrypt `PasswordHasher` and base-36 `UserIdGenerator`. |
| `SampleAspireMySQL.Core.UnitTest` / `Repositories.UnitTest` | Unit tests; the repository tests use the EF Core InMemory provider. |
| `SampleAspireMySQL.IntegrationTest` | In-process API tests with `WebApplicationFactory` and a substituted `IMediator`. No MySQL server is needed. |
| `SampleAspireMySQL.AppData.UnitTest` | Startup tests for the migration and seeding apps with a substituted migrator and `IUserRepository`. No MySQL server is needed. |

## API

| Route | Description |
|---|---|
| `POST /api/users` | Add a user (`userName`, `password`); returns the new id. |
| `GET /api/users/{id}` | Get a user by id (204 when not found). |
| `GET /api/users/{username}/username` | Get a user by username. |
| `GET /info` | Host information (also on the migration and seeding services). |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project SampleAspireMySQL.AppHost
```

To add a migration (requires the `dotnet-ef` tool; `MigrationsContextFactory` reads `ConnectionStrings:mysql`, for example from the `ConnectionStrings__mysql` environment variable):

```bash
dotnet ef migrations add <Name> --project SampleAspireMySQL.MigrationEntry
```

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
