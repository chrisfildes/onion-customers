using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnionCustomers.Domain.Entities;

namespace OnionCustomers.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.Property(e => e.Id)
            .HasColumnName("CustomerId");

        builder.Property(e => e.Name)
            .HasMaxLength(Customer.NameMaxLength);

        builder.Property(e => e.Email)
            .HasMaxLength(Customer.EmailMaxLength);

        builder.Property(e => e.CreatedAtUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        builder.Property(e => e.UpdatedAtUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
    }
}
