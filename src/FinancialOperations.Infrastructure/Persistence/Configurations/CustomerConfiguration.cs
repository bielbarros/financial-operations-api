using FinancialOperations.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialOperations.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).ValueGeneratedNever();

        builder.Property(customer => customer.Name)
            .HasMaxLength(Customer.NameMaxLength)
            .IsRequired();

        builder.Property(customer => customer.Document)
            .HasConversion(document => document.Value, value => new Document(value))
            .HasMaxLength(11)
            .IsRequired();

        builder.HasIndex(customer => customer.Document).IsUnique();

        builder.Property(customer => customer.Email)
            .HasMaxLength(320)
            .IsRequired();

        builder.Property(customer => customer.Status).HasConversion<int>();
    }
}