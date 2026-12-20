using FinancialOperations.Domain.Accounts;
using FinancialOperations.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialOperations.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(account => account.Id);
        builder.Property(account => account.Id).ValueGeneratedNever();

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(account => account.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(account => account.Number)
            .HasConversion(number => number.Value, value => new AccountNumber(value))
            .HasMaxLength(8)
            .IsRequired();

        builder.HasIndex(account => account.Number).IsUnique();

        builder.OwnsOne(account => account.Balance, balance =>
        {
            balance.Property(money => money.Amount)
                .HasColumnName("Balance")
                .HasPrecision(18, 2);

            balance.Property(money => money.Currency)
                .HasColumnName("Currency")
                .HasConversion<int>();
        });

        builder.Property(account => account.Status).HasConversion<int>();
        builder.Property(account => account.OpenedAt).IsRequired();

        builder.HasMany(account => account.Entries)
            .WithOne()
            .HasForeignKey("AccountId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(account => account.Entries)
            .HasField("_entries")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}