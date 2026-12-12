using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record TransferCommand(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    Currency Currency,
    DateTimeOffset OccurredAt,
    string Description);