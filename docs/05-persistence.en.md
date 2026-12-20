# Part 5 — Persistence

[Português](05-persistence.md) · English

Record of Infrastructure in `src/FinancialOperations.Infrastructure`. EF Core 9.0.13 maps the Domain to SQL Server. The `InitialCreate` migration was applied to the `FinancialOperations` database on `localhost`.

Trail context: [ROADMAP.en.md](ROADMAP.en.md).

## How the pieces fit

- The classes in `Persistence/Configurations` say which table and column each Domain value belongs in. The Domain did not receive database attributes.
- `FinancialOperationsDbContext` is the session. The `DbSet` properties are customers, accounts, and ledger entries. `ApplyConfigurationsFromAssembly` loads the three mappings.
- `CustomerRepository` and `AccountRepository` implement the Application interfaces.
- `UnitOfWork.SaveChangesAsync` calls the context save. One save is one transaction.

`Customer`, `Account`, and `LedgerEntry` received an empty private constructor. EF uses that door to rebuild a row that already exists, without generating another `Id`.

## Tables

| Table | Mapping points |
| --- | --- |
| `Customers` | CPF stored as 11 characters, unique index. Status as `int`. |
| `Accounts` | Balance `decimal(18,2)`. Unique number. `CustomerId` with `Restrict` delete. |
| `LedgerEntries` | `AccountId` exists only in the database. Deleting the account deletes the entries. Index on `AccountId` and `OccurredAt`. |

The statement reads `LedgerEntries` without tracking the entities, filters, orders newest first, and applies `Skip` and `Take`.

## Migration

File: `Persistence/Migrations/20261220123848_InitialCreate.cs`.

The `FinancialOperationsDbContextFactory` exists only for `dotnet ef`. Its connection string uses `localhost`, database `FinancialOperations`, and Windows authentication, with no password. The API does not read a connection string from configuration yet. That arrives in part 6.

Commands used, from the solution folder:

```powershell
dotnet ef migrations add InitialCreate --project src/FinancialOperations.Infrastructure --startup-project src/FinancialOperations.Infrastructure --output-dir Persistence/Migrations
dotnet ef database update --project src/FinancialOperations.Infrastructure --startup-project src/FinancialOperations.Infrastructure
```

## What this part left for later

The API does not register the `DbContext` or the repositories yet. No endpoint saves a customer or an account. JWT, Docker, and integration tests stay in later parts.
