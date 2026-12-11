using FinancialOperations.Domain.Customers;

namespace FinancialOperations.Domain.Exceptions;

public sealed class InactiveCustomerException : DomainException
{
    public InactiveCustomerException(CustomerStatus status)
        : base("Only an active customer can open an account.")
    {
        Status = status;
    }

    public CustomerStatus Status { get; }
}