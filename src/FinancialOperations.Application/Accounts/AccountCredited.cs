using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record AccountCredited(
    Guid AccountId,
    Guid EntryId,
    decimal Balance,
    Currency Currency);