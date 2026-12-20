using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FinancialOperations.Infrastructure.Persistence;

public sealed class FinancialOperationsDbContextFactory : IDesignTimeDbContextFactory<FinancialOperationsDbContext>
{
    public FinancialOperationsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<FinancialOperationsDbContext>()
            .UseSqlServer("Server=localhost;Database=FinancialOperations;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new FinancialOperationsDbContext(options);
    }
}