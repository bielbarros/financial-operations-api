using FinancialOperations.Application.Abstractions;
using FinancialOperations.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace FinancialOperations.Infrastructure.Persistence;

public sealed class AccountRepository : IAccountRepository
{
    private readonly FinancialOperationsDbContext _context;

    public AccountRepository(FinancialOperationsDbContext context)
    {
        _context = context;
    }

    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Accounts.FirstOrDefaultAsync(account => account.Id == id, cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return _context.Accounts.CountAsync(cancellationToken);
    }

    public Task AddAsync(Account account, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _context.Accounts.Add(account);
        return Task.CompletedTask;
    }

    public async Task<LedgerEntryPage> ListEntriesAsync(EntryListCriteria criteria, CancellationToken cancellationToken)
    {
        var query = _context.LedgerEntries
            .AsNoTracking()
            .Where(entry => EF.Property<Guid>(entry, "AccountId") == criteria.AccountId);

        if (criteria.From is not null)
        {
            query = query.Where(entry => entry.OccurredAt >= criteria.From);
        }

        if (criteria.To is not null)
        {
            query = query.Where(entry => entry.OccurredAt <= criteria.To);
        }

        if (criteria.Direction is not null)
        {
            query = query.Where(entry => entry.Direction == criteria.Direction);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var entries = await query
            .OrderByDescending(entry => entry.OccurredAt)
            .ThenBy(entry => entry.Id)
            .Skip(criteria.Skip)
            .Take(criteria.Take)
            .ToListAsync(cancellationToken);

        return new LedgerEntryPage(totalCount, entries);
    }
}