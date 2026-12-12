using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record CreditAccountCommand(
    Guid AccountId,
    decimal Amount,
    Currency Currency,
    DateTimeOffset OccurredAt,
    string Description);