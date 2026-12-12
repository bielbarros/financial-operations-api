using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record AccountOpened(
    Guid Id,
    Guid CustomerId,
    string Number,
    decimal Balance,
    Currency Currency,
    AccountStatus Status,
    DateTimeOffset OpenedAt);