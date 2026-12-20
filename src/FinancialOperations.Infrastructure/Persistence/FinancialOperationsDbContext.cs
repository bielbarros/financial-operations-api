using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Customers;
using FinancialOperations.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FinancialOperations.Infrastructure.Persistence;

public sealed class FinancialOperationsDbContext : DbContext
{
    public FinancialOperationsDbContext(DbContextOptions<FinancialOperationsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinancialOperationsDbContext).Assembly);
    }
}