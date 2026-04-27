using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Domain.Subscriptions;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

public sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PlanId).IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>();

        builder.Property(x => x.BillingCycle)
            .HasConversion<string>();

        builder.OwnsOne(x => x.Price, m =>
        {
            m.Property(v => v.Amount);
            m.Property(v => v.Currency);
        });

        builder.Ignore(x => x.DomainEvents);
    }
}
