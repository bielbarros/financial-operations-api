using FinancialOperations.Application.Abstractions;

namespace FinancialOperations.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly FinancialOperationsDbContext _context;

    public UnitOfWork(FinancialOperationsDbContext context)
    {
        _context = context;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}