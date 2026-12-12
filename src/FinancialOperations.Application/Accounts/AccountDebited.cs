using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record AccountDebited(
    Guid AccountId,
    Guid EntryId,
    decimal Balance,
    Currency Currency);