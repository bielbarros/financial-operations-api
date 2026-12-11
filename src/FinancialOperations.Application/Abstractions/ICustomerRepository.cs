using FinancialOperations.Domain.Customers;

namespace FinancialOperations.Application.Abstractions;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken cancellationToken);
}