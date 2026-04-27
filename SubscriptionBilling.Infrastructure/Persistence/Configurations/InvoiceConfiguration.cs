using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Domain.Invoices;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasConversion<string>();

        builder.OwnsOne(x => x.Amount, m =>
        {
            m.Property(v => v.Amount);
            m.Property(v => v.Currency);
        });

        builder.Ignore(x => x.DomainEvents);
    }
}