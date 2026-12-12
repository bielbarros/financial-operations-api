using FinancialOperations.Domain.Ledger;

namespace FinancialOperations.Application.Abstractions;

public sealed record LedgerEntryPage(int TotalCount, IReadOnlyList<LedgerEntry> Entries);