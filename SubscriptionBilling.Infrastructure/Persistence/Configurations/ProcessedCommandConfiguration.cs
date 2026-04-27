using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Infrastructure.Idempotency;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

public sealed class ProcessedCommandConfiguration : IEntityTypeConfiguration<ProcessedCommand>
{
    public void Configure(EntityTypeBuilder<ProcessedCommand> builder)
    {
        builder.HasKey(x => x.IdempotencyKey);
        builder.Property(x => x.Result).IsRequired();
        builder.Property(x => x.ProcessedAt).IsRequired();
    }
}