using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record TransferCompleted(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    Guid DebitEntryId,
    Guid CreditEntryId,
    decimal SourceBalance,
    decimal DestinationBalance,
    Currency Currency);