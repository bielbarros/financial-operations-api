using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Accounts;

namespace FinancialOperations.Application.Accounts;

public sealed class OpenAccount
{
    private readonly ICustomerRepository _customers;
    private readonly IAccountRepository _accounts;
    private readonly IUnitOfWork _unitOfWork;

    public OpenAccount(ICustomerRepository customers, IAccountRepository accounts, IUnitOfWork unitOfWork)
    {
        _customers = customers;
        _accounts = accounts;
        _unitOfWork = unitOfWork;
    }

    public async Task<AccountOpened> ExecuteAsync(OpenAccountCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var customer = await _customers.GetByIdAsync(command.CustomerId, cancellationToken);

        if (customer is null)
        {
            throw new CustomerNotFoundException(command.CustomerId);
        }

        var count = await _accounts.CountAsync(cancellationToken);
        var number = new AccountNumber((count + 1).ToString("D8"));
        var account = new Account(customer, number, command.Currency, command.OpenedAt);

        await _accounts.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountOpened(
            account.Id,
            account.CustomerId,
            account.Number.Value,
            account.Balance.Amount,
            account.Balance.Currency,
            account.Status,
            account.OpenedAt);
    }
}