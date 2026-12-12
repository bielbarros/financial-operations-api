namespace FinancialOperations.Application.Accounts;

public sealed record AccountStatement(
    Guid AccountId,
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<StatementEntry> Entries);