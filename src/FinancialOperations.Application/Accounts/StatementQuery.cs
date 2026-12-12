using FinancialOperations.Domain.Ledger;

namespace FinancialOperations.Application.Accounts;

public sealed record StatementQuery(
    Guid AccountId,
    int Page,
    int PageSize,
    DateTimeOffset? From,
    DateTimeOffset? To,
    EntryDirection? Direction);