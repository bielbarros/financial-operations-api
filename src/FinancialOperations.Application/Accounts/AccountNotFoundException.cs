namespace FinancialOperations.Application.Accounts;

public sealed class AccountNotFoundException : Exception
{
    public AccountNotFoundException(Guid accountId)
        : base("Account was not found.")
    {
        AccountId = accountId;
    }

    public Guid AccountId { get; }
}