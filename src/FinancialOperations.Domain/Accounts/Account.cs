using FinancialOperations.Domain.Customers;
using FinancialOperations.Domain.Exceptions;
using FinancialOperations.Domain.Ledger;
using FinancialOperations.Domain.Shared;

namespace FinancialOperations.Domain.Accounts;

public sealed class Account
{
    private readonly List<LedgerEntry> _entries = [];

    public Guid Id { get; }
    public Guid CustomerId { get; }
    public AccountNumber Number { get; }
    public Money Balance { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTimeOffset OpenedAt { get; }
    public IReadOnlyList<LedgerEntry> Entries => _entries;

    #pragma warning disable CS8618
    private Account()
    {
    }
    #pragma warning restore CS8618

    public Account(Customer customer, AccountNumber number, Currency currency, DateTimeOffset openedAt)
    {
        if (customer is null)
        {
            throw new ArgumentNullException(nameof(customer));
        }

        if (customer.Status != CustomerStatus.Active)
        {
            throw new InactiveCustomerException(customer.Status);
        }

        if (number is null)
        {
            throw new ArgumentNullException(nameof(number));
        }

        if (openedAt == default)
        {
            throw new ArgumentException("Opened at is required.", nameof(openedAt));
        }

        Id = Guid.NewGuid();
        CustomerId = customer.Id;
        Number = number;
        Balance = Money.Zero(currency);
        Status = AccountStatus.Active;
        OpenedAt = openedAt;
    }

    public void Block()
    {
        if (Status != AccountStatus.Active)
        {
            throw new InvalidOperationException("Only an active account can be blocked.");
        }

        Status = AccountStatus.Blocked;
    }

    public void Activate()
    {
        if (Status != AccountStatus.Blocked)
        {
            throw new InvalidOperationException("Only a blocked account can be activated.");
        }

        Status = AccountStatus.Active;
    }

    public void Close()
    {
        if (Status == AccountStatus.Closed)
        {
            throw new InvalidOperationException("Account is already closed.");
        }

        Status = AccountStatus.Closed;
    }

    public LedgerEntry Credit(Money amount, DateTimeOffset occurredAt, string description)
    {
        EnsureActive();
        EnsureSameCurrency(amount);

        var entry = new LedgerEntry(amount, EntryDirection.Credit, occurredAt, description);
        Balance = Balance.Add(amount);
        _entries.Add(entry);
        return entry;
    }

    public LedgerEntry Debit(Money amount, DateTimeOffset occurredAt, string description)
    {
        EnsureActive();
        EnsureSameCurrency(amount);

        if (amount.Amount > Balance.Amount)
        {
            throw new InsufficientBalanceException(Balance, amount);
        }

        var entry = new LedgerEntry(amount, EntryDirection.Debit, occurredAt, description);
        Balance = Balance.Subtract(amount);
        _entries.Add(entry);
        return entry;
    }

    public override bool Equals(object? obj) => obj is Account other && other.Id == Id;

    public override int GetHashCode() => Id.GetHashCode();

    private void EnsureActive()
    {
        if (Status != AccountStatus.Active)
        {
            throw new InactiveAccountException(Status);
        }
    }

    private void EnsureSameCurrency(Money amount)
    {
        if (amount is null)
        {
            throw new ArgumentNullException(nameof(amount));
        }

        if (amount.Currency != Balance.Currency)
        {
            throw new InvalidOperationException("Money operations require the same currency.");
        }
    }
}