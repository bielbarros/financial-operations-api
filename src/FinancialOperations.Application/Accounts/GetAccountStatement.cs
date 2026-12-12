using FinancialOperations.Application.Abstractions;

namespace FinancialOperations.Application.Accounts;

public sealed class GetAccountStatement
{
    public const int MaxPageSize = 100;

    private readonly IAccountRepository _accounts;

    public GetAccountStatement(IAccountRepository accounts)
    {
        _accounts = accounts;
    }

    public async Task<AccountStatement> ExecuteAsync(StatementQuery query, CancellationToken cancellationToken)
    {
        if (query is null)
        {
            throw new ArgumentNullException(nameof(query));
        }

        if (query.Page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(query.Page), "Page starts at 1.");
        }

        if (query.PageSize < 1 || query.PageSize > MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(query.PageSize), $"Page size must be between 1 and {MaxPageSize}.");
        }

        if (query.From > query.To)
        {
            throw new ArgumentException("From must be earlier than or equal to To.", nameof(query));
        }

        var account = await _accounts.GetByIdAsync(query.AccountId, cancellationToken);

        if (account is null)
        {
            throw new AccountNotFoundException(query.AccountId);
        }

        var page = await _accounts.ListEntriesAsync(
            new EntryListCriteria(
                query.AccountId,
                query.From,
                query.To,
                query.Direction,
                (query.Page - 1) * query.PageSize,
                query.PageSize),
            cancellationToken);

        var entries = page.Entries
            .Select(entry => new StatementEntry(
                entry.Id,
                entry.Amount.Amount,
                entry.Amount.Currency,
                entry.Direction,
                entry.OccurredAt,
                entry.Description))
            .ToList();

        return new AccountStatement(account.Id, query.Page, query.PageSize, page.TotalCount, entries);
    }
}