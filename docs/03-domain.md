# Parte 3 — Domínio

Português · [English](03-domain.en.md)

Registro do Domain em `src/FinancialOperations.Domain`. As regras estão em C# e não conhecem EF Core, SQL Server nem HTTP.

Contexto da trilha: [ROADMAP.md](ROADMAP.md).

## O que existe

| Pasta | Tipos |
| --- | --- |
| `Customers` | `Customer`, `CustomerStatus`, `Document` |
| `Accounts` | `Account`, `AccountStatus`, `AccountNumber` |
| `Ledger` | `LedgerEntry`, `EntryDirection` |
| `Shared` | `Money`, `Currency` |
| `Exceptions` | `DomainException` e as recusas de negócio |

`Customer` e `Account` são entidades: a igualdade é o `Id`. `Money`, `AccountNumber` e `Document` são value objects: a igualdade é o valor. `LedgerEntry` é entidade imutável. O construtor dele é `internal`, então só o Domain cria um lançamento. Quem chama isso é `Account.Credit` e `Account.Debit`.

## Regras que o código protege

- `Money` usa `decimal`, recusa valor negativo e mais de duas casas, e só soma ou subtrai a mesma moeda. Hoje a moeda é `Brl`.
- O número da conta é texto com exatamente 8 dígitos, para os zeros à esquerda permanecerem.
- O documento é um CPF de 11 dígitos com dígito verificador. Sequência de dígitos iguais é recusada.
- Cliente inativo não abre conta. A conta nasce com saldo zero, em `Money.Zero`.
- Só conta `Active` credita ou debita. `Blocked` pode voltar a `Active`. `Closed` é terminal.
- Débito maior que o saldo lança `InsufficientBalanceException` antes de criar o lançamento. A regra está no `if` de `Account.Debit`.
- Transferência para a mesma conta lança `SameAccountTransferException`. O caso de uso é quem enxerga as duas contas.

`Credit` e `Debit` criam o `LedgerEntry`, atualizam `Balance` e acrescentam o lançamento na lista privada `_entries`. `Balance` tem `private set`.

## O que esta parte deixou para depois

A Application chama essas regras. O banco persiste essas classes. Os testes de saldo insuficiente e conta inativa entram na parte 11.
