namespace FinancialOperations.Application.Accounts;

public sealed class CustomerNotFoundException : Exception
{
    public CustomerNotFoundException(Guid customerId)
        : base("Customer was not found.")
    {
        CustomerId = customerId;
    }

    public Guid CustomerId { get; }
}