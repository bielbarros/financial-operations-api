using FinancialOperations.Domain.Ledger;

namespace FinancialOperations.Application.Abstractions;

public sealed record EntryListCriteria(
    Guid AccountId,
    DateTimeOffset? From,
    DateTimeOffset? To,
    EntryDirection? Direction,
    int Skip,
    int Take);