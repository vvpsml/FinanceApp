# FinanceApp

Personal finance API that tracks income and expenses by category. Built with C# and .NET 10, following Clean Architecture.

> **Status:** work in progress. The domain model, repository interfaces and EF Core mapping are on the [`develop`](https://github.com/vvpsml/FinanceApp/tree/develop) branch. Repository implementations, use cases, finance endpoints and unit tests are not implemented yet.

## Structure

| Project | Responsibility |
| --- | --- |
| `FinanceApp.Domain` | Entities (`Category`, `Transaction`), enums and repository interfaces |
| `FinanceApp.Application` | Use cases |
| `FinanceApp.Infrastructure` | EF Core `DbContext`, entity configurations and PostgreSQL provider |
| `FinanceApp.Api` | ASP.NET Core entry point with OpenAPI |
| `FinanceApp.UnitTests` | xUnit test project |

Dependencies point inward: the domain references no other project.

## Tech stack

C#, .NET 10, ASP.NET Core, Entity Framework Core, PostgreSQL, Docker Compose, xUnit

## Running locally

Requires the .NET 10 SDK.

```bash
git clone -b develop https://github.com/vvpsml/FinanceApp.git
cd FinanceApp
dotnet run --project src/FinanceApp.Api
```
