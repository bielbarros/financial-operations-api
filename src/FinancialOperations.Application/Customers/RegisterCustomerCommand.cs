namespace FinancialOperations.Application.Customers;

public sealed record RegisterCustomerCommand(string Name, string Document, string Email);