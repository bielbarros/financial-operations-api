# Part 4 — Application

[Português](04-application.md) · English

Record of the use cases in `src/FinancialOperations.Application`. Each operation has an input, an output, and a class with `ExecuteAsync`. Application references Domain and does not reference `DbContext`.

Trail context: [ROADMAP.en.md](ROADMAP.en.md).

## Contracts

| Interface | Purpose |
| --- | --- |
| `ICustomerRepository` | Load a customer by `Id` and mark a new customer. |
| `IAccountRepository` | Load an account, count accounts, mark a new account, and list a paged statement. |
| `IUnitOfWork` | Commit, in one `SaveChangesAsync`, what the session observed. |

`AddAsync` does not write to the database. It only marks the object as new. The write is `SaveChangesAsync`. That is why a transfer debits, credits, and commits once.

## Use cases

| Class | What it does |
| --- | --- |
| `RegisterCustomer` | Creates the customer in the Domain and asks to save. |
| `OpenAccount` | Loads the customer, builds the 8-digit number from the account count, and opens the account. |
| `CreditAccount` | Loads the account, calls `Credit`, and commits. |
| `DebitAccount` | Loads the account, calls `Debit`, and commits. Insufficient balance comes from the Domain. |
| `TransferBetweenAccounts` | Rejects the same account, debits the source, credits the destination, and commits once. |
| `GetAccountStatement` | Validates page and period and asks the repository for the slice. It does not call `SaveChangesAsync`. |

The statement page starts at 1. The maximum size is 100. `Skip` and `Take` are calculated in the use case. Date and direction filters are optional. The agreed order, newest first, belongs to the repository implementation.

A missing customer or account throws `CustomerNotFoundException` or `AccountNotFoundException`, in Application. The Domain does not know that a lookup returned nothing.

## What this part left for later

The interfaces received implementations in part 5. The API does not call these use cases yet. CPF uniqueness on registration is enforced by the unique database index created in part 5.
