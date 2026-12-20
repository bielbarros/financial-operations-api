using FinancialOperations.Domain.Ledger;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialOperations.Infrastructure.Persistence.Configurations;

public sealed class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
{
    public void Configure(EntityTypeBuilder<LedgerEntry> builder)
    {
        builder.ToTable("LedgerEntries");

        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).ValueGeneratedNever();

        builder.Property<Guid>("AccountId").IsRequired();

        builder.OwnsOne(entry => entry.Amount, amount =>
        {
            amount.Property(money => money.Amount)
                .HasColumnName("Amount")
                .HasPrecision(18, 2);

            amount.Property(money => money.Currency)
                .HasColumnName("Currency")
                .HasConversion<int>();
        });

        builder.Property(entry => entry.Direction).HasConversion<int>();
        builder.Property(entry => entry.OccurredAt).IsRequired();

        builder.Property(entry => entry.Description)
            .HasMaxLength(LedgerEntry.DescriptionMaxLength)
            .IsRequired();

        builder.HasIndex("AccountId", nameof(LedgerEntry.OccurredAt));
    }
}