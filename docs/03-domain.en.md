# Part 3 — Domain

[Português](03-domain.md) · English

Record of the Domain in `src/FinancialOperations.Domain`. The rules are in C# and do not know EF Core, SQL Server, or HTTP.

Trail context: [ROADMAP.en.md](ROADMAP.en.md).

## What exists

| Folder | Types |
| --- | --- |
| `Customers` | `Customer`, `CustomerStatus`, `Document` |
| `Accounts` | `Account`, `AccountStatus`, `AccountNumber` |
| `Ledger` | `LedgerEntry`, `EntryDirection` |
| `Shared` | `Money`, `Currency` |
| `Exceptions` | `DomainException` and the business refusals |

`Customer` and `Account` are entities: equality is the `Id`. `Money`, `AccountNumber`, and `Document` are value objects: equality is the value. `LedgerEntry` is an immutable entity. Its constructor is `internal`, so only the Domain creates an entry. `Account.Credit` and `Account.Debit` are the callers.

## Rules the code protects

- `Money` uses `decimal`, rejects a negative amount and more than two decimal places, and adds or subtracts only the same currency. The currency today is `Brl`.
- An account number is text with exactly 8 digits, so leading zeros stay.
- A document is an 11-digit CPF with check digits. A repeated-digit sequence is rejected.
- An inactive customer cannot open an account. The account starts with a zero balance, from `Money.Zero`.
- Only an `Active` account credits or debits. `Blocked` can return to `Active`. `Closed` is terminal.
- A debit larger than the balance throws `InsufficientBalanceException` before the entry is created. The rule is the `if` in `Account.Debit`.
- A transfer to the same account throws `SameAccountTransferException`. The use case is what sees both accounts.

`Credit` and `Debit` create the `LedgerEntry`, update `Balance`, and append the entry to the private list `_entries`. `Balance` has a `private set`.

## What this part left for later

Application calls these rules. The database persists these classes. Tests for insufficient balance and an inactive account arrive in part 11.
