using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Exceptions;
using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Application.Accounts;

public sealed class TransferBetweenAccounts
{
    private readonly IAccountRepository _accounts;
    private readonly IUnitOfWork _unitOfWork;

    public TransferBetweenAccounts(IAccountRepository accounts, IUnitOfWork unitOfWork)
    {
        _accounts = accounts;
        _unitOfWork = unitOfWork;
    }

    public async Task<TransferCompleted> ExecuteAsync(TransferCommand command, CancellationToken cancellationToken)
    {
        if (command is null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        if (command.SourceAccountId == command.DestinationAccountId)
        {
            var same = await _accounts.GetByIdAsync(command.SourceAccountId, cancellationToken);

            if (same is null)
            {
                throw new AccountNotFoundException(command.SourceAccountId);
            }

            throw new SameAccountTransferException(same.Number);
        }

        var source = await _accounts.GetByIdAsync(command.SourceAccountId, cancellationToken);
        var destination = await _accounts.GetByIdAsync(command.DestinationAccountId, cancellationToken);

        if (source is null)
        {
            throw new AccountNotFoundException(command.SourceAccountId);
        }

        if (destination is null)
        {
            throw new AccountNotFoundException(command.DestinationAccountId);
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var debit = source.Debit(
                new Money(command.Amount, command.Currency),
                command.OccurredAt,
                command.Description);

            var credit = destination.Credit(
                new Money(command.Amount, command.Currency),
                command.OccurredAt,
                command.Description);

            await _unitOfWork.SaveChangesAsync(ct);

            return new TransferCompleted(
                source.Id,
                destination.Id,
                debit.Id,
                credit.Id,
                source.Balance.Amount,
                destination.Balance.Amount,
                command.Currency);
        }, cancellationToken);
    }
}