# Financial Operations API

[English](README.md) · Português

API fictícia de clientes, contas, lançamentos e transferências. É um projeto de portfólio para praticar Clean Architecture em .NET, da solution vazia até persistência, HTTP, autenticação e testes.

## Stack

.NET 9 · C# · ASP.NET Core · EF Core · SQL Server · JWT · OpenAPI · Docker

EF Core e SQL Server já estão no repositório. JWT e Docker entram em partes posteriores. O host da Api existe e ainda não tem endpoint de negócio.

## Estado

As partes 3 a 5 estão feitas: regras de domínio, casos de uso e a migration inicial do banco. A parte 6, a Api HTTP, ainda não começou.

| Projeto | Papel hoje |
| --- | --- |
| `FinancialOperations.Domain` | Clientes, contas, lançamentos, dinheiro e as regras que os protegem. Nenhuma referência de projeto. |
| `FinancialOperations.Application` | Casos de uso e contratos de persistência. Referencia só o Domain. |
| `FinancialOperations.Infrastructure` | Mapeamentos do EF Core, repositórios e a migration `InitialCreate`. Referencia Application e Domain. |
| `FinancialOperations.Api` | Host ASP.NET Core. Ainda sem endpoint de negócio. |
| `FinancialOperations.UnitTests` | xUnit. Referencia Domain e Application. |
| `FinancialOperations.IntegrationTests` | xUnit. Referencia a Api. |

`dotnet build` e `dotnet test` passam. Os dois testes ainda são o exemplo vazio do template. Os testes de domínio entram na parte 11.

## Build

Nesta pasta:

```powershell
dotnet build
dotnet test
```

A migration já foi aplicada num SQL Server local, no banco `FinancialOperations` em `localhost`. A Api ainda não lê esse banco.

## Documentação

Cada documento em `docs/` existe em português e em inglês. O inglês usa o sufixo `.en.md`.

- [Roteiro](docs/ROADMAP.md) — as doze partes e a ordem em que são construídas · [English](docs/ROADMAP.en.md)
- [Parte 2 — esqueleto da solution](docs/02-esqueleto-da-solution.md) · [English](docs/02-esqueleto-da-solution.en.md)
- [Parte 3 — domínio](docs/03-domain.md) · [English](docs/03-domain.en.md)
- [Parte 4 — application](docs/04-application.md) · [English](docs/04-application.en.md)
- [Parte 5 — persistência](docs/05-persistence.md) · [English](docs/05-persistence.en.md)
