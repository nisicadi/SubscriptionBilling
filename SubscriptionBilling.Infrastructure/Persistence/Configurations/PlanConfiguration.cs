using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Domain.Plans;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

public sealed class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.BillingCycle)
            .HasConversion<string>();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.OwnsOne(x => x.Price, m =>
        {
            m.Property(v => v.Amount);
            m.Property(v => v.Currency);
        });

        builder.Ignore(x => x.DomainEvents);
    }
}
