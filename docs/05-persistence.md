# Parte 5 — Persistência

Português · [English](05-persistence.en.md)

Registro da Infrastructure em `src/FinancialOperations.Infrastructure`. O EF Core 9.0.13 mapeia o Domain para o SQL Server. A migration `InitialCreate` foi aplicada no banco `FinancialOperations` em `localhost`.

Contexto da trilha: [ROADMAP.md](ROADMAP.md).

## Como as peças se encaixam

- As classes em `Persistence/Configurations` dizem em qual tabela e coluna cada dado do Domain cabe. O Domain não ganhou atributo de banco.
- `FinancialOperationsDbContext` é a sessão. Os `DbSet` são clientes, contas e lançamentos. `ApplyConfigurationsFromAssembly` carrega os três mapeamentos.
- `CustomerRepository` e `AccountRepository` implementam as interfaces da Application.
- `UnitOfWork.SaveChangesAsync` chama o save do contexto. Um save é uma transação.

`Customer`, `Account` e `LedgerEntry` ganharam um construtor privado e vazio. O EF usa essa porta para remontar uma linha que já existe, sem gerar outro `Id`.

## Tabelas

| Tabela | Pontos do mapeamento |
| --- | --- |
| `Customers` | CPF gravado como 11 caracteres, índice único. Status como `int`. |
| `Accounts` | Saldo `decimal(18,2)`. Número único. `CustomerId` com exclusão `Restrict`. |
| `LedgerEntries` | `AccountId` existe só no banco. Exclusão da conta apaga os lançamentos. Índice em `AccountId` e `OccurredAt`. |

O extrato lê `LedgerEntries` sem rastrear as entidades, filtra, ordena da data mais recente para a mais antiga e aplica `Skip` e `Take`.

## Migration

Arquivo: `Persistence/Migrations/20261220123848_InitialCreate.cs`.

A factory `FinancialOperationsDbContextFactory` existe só para o `dotnet ef`. A connection string dela usa `localhost`, banco `FinancialOperations` e login do Windows, sem senha. A Api ainda não lê connection string de configuração. Isso entra na parte 6.

Comandos usados, na pasta da solution:

```powershell
dotnet ef migrations add InitialCreate --project src/FinancialOperations.Infrastructure --startup-project src/FinancialOperations.Infrastructure --output-dir Persistence/Migrations
dotnet ef database update --project src/FinancialOperations.Infrastructure --startup-project src/FinancialOperations.Infrastructure
```

## O que esta parte deixou para depois

A Api ainda não registra o `DbContext` nem os repositórios. Nenhum endpoint grava cliente ou conta. JWT, Docker e testes de integração continuam nas partes seguintes.
