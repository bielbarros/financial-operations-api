using FinancialOperations.Domain.Accounts;

namespace FinancialOperations.Application.Abstractions;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);

    Task AddAsync(Account account, CancellationToken cancellationToken);

    Task<LedgerEntryPage> ListEntriesAsync(EntryListCriteria criteria, CancellationToken cancellationToken);
}