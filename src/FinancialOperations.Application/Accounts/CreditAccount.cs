using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed class CreditAccount
{
    private readonly IAccountRepository _accounts;
    private readonly IUnitOfWork _unitOfWork;

    public CreditAccount(IAccountRepository accounts, IUnitOfWork unitOfWork)
    {
        _accounts = accounts;
        _unitOfWork = unitOfWork;
    }

    public async Task<AccountCredited> ExecuteAsync(CreditAccountCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        var account = await _accounts.GetByIdAsync(command.AccountId, cancellationToken);

        if (account is null)
        {
            throw new AccountNotFoundException(command.AccountId);
        }

        var entry = account.Credit(
            new Money(command.Amount, command.Currency),
            command.OccurredAt,
            command.Description);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountCredited(account.Id, entry.Id, account.Balance.Amount, account.Balance.Currency);
    }
}