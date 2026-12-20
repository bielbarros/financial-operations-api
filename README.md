# Financial Operations API

English · [Português](README.pt-BR.md)

Fictional API for customer, account, ledger, and transfer operations. It is a portfolio project for practicing Clean Architecture on .NET, from an empty solution through persistence, HTTP, authentication, and tests.

## Stack

.NET 9 · C# · ASP.NET Core · EF Core · SQL Server · JWT · OpenAPI · Docker

EF Core and SQL Server are in the repository. JWT and Docker are introduced in later steps. The API host exists and still has no business endpoints.

## Status

Parts 3 to 5 are done: domain rules, use cases, and the initial database migration. Part 6, the HTTP API, has not started.

| Project | Role today |
| --- | --- |
| `FinancialOperations.Domain` | Customers, accounts, ledger entries, money, and the rules that protect them. No project references. |
| `FinancialOperations.Application` | Use cases and persistence contracts. References Domain only. |
| `FinancialOperations.Infrastructure` | EF Core mappings, repositories, and the `InitialCreate` migration. References Application and Domain. |
| `FinancialOperations.Api` | ASP.NET Core host. No business endpoints yet. |
| `FinancialOperations.UnitTests` | xUnit. References Domain and Application. |
| `FinancialOperations.IntegrationTests` | xUnit. References the API. |

`dotnet build` and `dotnet test` succeed. The two tests are still the empty template facts. Domain tests arrive in part 11.

## Build

From this folder:

```powershell
dotnet build
dotnet test
```

The migration has already been applied to a local SQL Server database named `FinancialOperations` on `localhost`. The API does not read that database yet.

## Documentation

Every document in `docs/` exists in Portuguese and English. English files use the `.en.md` suffix.

- [Roadmap](docs/ROADMAP.en.md) — the twelve parts and the order they are built · [Português](docs/ROADMAP.md)
- [Part 2 — solution skeleton](docs/02-esqueleto-da-solution.en.md) · [Português](docs/02-esqueleto-da-solution.md)
- [Part 3 — domain](docs/03-domain.en.md) · [Português](docs/03-domain.md)
- [Part 4 — application](docs/04-application.en.md) · [Português](docs/04-application.md)
- [Part 5 — persistence](docs/05-persistence.en.md) · [Português](docs/05-persistence.md)
