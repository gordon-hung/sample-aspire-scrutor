# sample-aspire-scrutor

[![Build & Test](https://github.com/gordon-hung/sample-aspire-scrutor/actions/workflows/build.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-scrutor/actions/workflows/build.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-aspire-scrutor) [![codecov](https://codecov.io/gh/gordon-hung/sample-aspire-scrutor/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-aspire-scrutor) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-aspire-scrutor&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-aspire-scrutor) [![OSV-Scanner](https://github.com/gordon-hung/sample-aspire-scrutor/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-aspire-scrutor/actions/workflows/osv-scanner.yml)

**English** | [繁體中文](README.zh-TW.md)

> Scrutor - I search or examine thoroughly; I probe, investigate or scrutinize. — [Wiktionary](https://en.wiktionary.org/wiki/scrutor)

A .NET Aspire sample that uses [Scrutor](https://www.nuget.org/packages/Scrutor) to **decorate** a MongoDB repository with Redis caches. Scrutor adds assembly scanning and decoration extensions to `Microsoft.Extensions.DependencyInjection`; here `Decorate<IUserRepository>` wraps the repository twice, so callers get caching without the repository knowing about Redis. The Aspire app host starts MongoDB, Redis (with Redis Commander) and the Web API.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- Aspire 17 (`Aspire.Hosting.MongoDB`, `Aspire.Hosting.Redis`, `Aspire.MongoDB.Driver`, `Aspire.StackExchange.Redis`)
- Scrutor 7, MongoDB.Driver 3, StackExchange.Redis
- MediatR 12.5.0 (the last Apache-2.0 release; MediatR 13+ requires a commercial licence)
- BCrypt.Net-Next for password hashing
- xUnit and NSubstitute

## Decorator chain

```text
IUserRepository
 └─ UserRedisCacheGetIdRepository   caches GetIdAsync (username → id) for 3 minutes
     └─ UserRedisCacheGetRepository  caches GetAsync (id → user) for 1 minute; UpdatePasswordAsync evicts it
         └─ UserRepository           MongoDB (database "sample", collection "user")
```

If Redis fails, the cache decorators log the error and fall back to the inner repository.

## Project structure

| Project | Responsibility |
|---|---|
| `SampleAspireScrutor.AppHost` | Aspire app host. Adds `Mongo`/`Mongodb`, `Redis` (with Redis Commander) and the RESTful project with `AddDotnetProject`. |
| `SampleAspireScrutor.ServiceDefaults` | Shared Aspire defaults: OpenTelemetry, health checks, service discovery and resilience. |
| `SampleAspireScrutor.RESTful` | Web API. `UsersController` sends MediatR requests; a seed user `Gordon_Hung` is added at startup. |
| `SampleAspireScrutor.Core` | Application layer: MediatR handlers (add, get, get by username, update password, login) and abstractions. |
| `SampleAspireScrutor.Repositories` | MongoDB repository, the two Redis cache decorators, BCrypt hasher, id generator and the Scrutor registration (`AddSampleAspireScrutorRepository`). |
| `*.UnitTest` | Unit tests for Core, Repositories (MongoDB and Redis faked with NSubstitute, decoration order) and RESTful. No MongoDB or Redis server is needed. |

## API

| Route | Description |
|---|---|
| `GET /api/users/new-id` | Generate a new user id. |
| `POST /api/users` | Add a user (`userName`, `password`). |
| `GET /api/users/{id}/id` | Get a user by id. |
| `GET /api/users/{username}/username` | Get a user by username. |
| `PUT /api/users/{id}/password` | Update the password. |
| `POST /api/users/login` | Verify a username and password. |
| `GET /info` | Host information. |

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and a container runtime such as Docker Desktop.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project SampleAspireScrutor.AppHost
```

Use `SampleAspireScrutor.RESTful/SampleAspireScrutor.RESTful.http` or `/swagger` to try the API, and Redis Commander (from the Aspire dashboard) to watch the cache keys.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
