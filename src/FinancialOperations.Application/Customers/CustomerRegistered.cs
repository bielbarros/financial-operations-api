using FinancialOperations.Domain.Customers;

namespace FinancialOperations.Application.Customers;

public sealed record CustomerRegistered(Guid Id, string Name, string Document, string Email, CustomerStatus Status);