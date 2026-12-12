using FinancialOperations.Domain.Accounts;

namespace FinancialOperations.Application.Abstractions;

public interface IAccountRepository
{
    Task<int> CountAsync(CancellationToken cancellationToken);

    Task AddAsync(Account account, CancellationToken cancellationToken);
}