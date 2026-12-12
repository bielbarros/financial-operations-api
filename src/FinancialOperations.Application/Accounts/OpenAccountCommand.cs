using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed record OpenAccountCommand(Guid CustomerId, Currency Currency, DateTimeOffset OpenedAt);