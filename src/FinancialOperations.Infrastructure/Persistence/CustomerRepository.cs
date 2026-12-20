using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace FinancialOperations.Infrastructure.Persistence;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly FinancialOperationsDbContext _context;

    public CustomerRepository(FinancialOperationsDbContext context)
    {
        _context = context;
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Customers.FirstOrDefaultAsync(customer => customer.Id == id, cancellationToken);
    }

    public Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _context.Customers.Add(customer);
        return Task.CompletedTask;
    }
}