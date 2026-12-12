using FinancialOperations.Domain.Ledger;
using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record StatementEntry(
    Guid Id,
    decimal Amount,
    Currency Currency,
    EntryDirection Direction,
    DateTimeOffset OccurredAt,
    string Description);