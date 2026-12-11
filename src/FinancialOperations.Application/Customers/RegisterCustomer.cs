using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Customers;

namespace FinancialOperations.Application.Customers;

public sealed class RegisterCustomer
{
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCustomer(ICustomerRepository customers, IUnitOfWork unitOfWork)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerRegistered> ExecuteAsync(RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var customer = new Customer(command.Name, new Document(command.Document), command.Email);

        await _customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CustomerRegistered(
            customer.Id,
            customer.Name,
            customer.Document.Value,
            customer.Email,
            customer.Status);
    }
}