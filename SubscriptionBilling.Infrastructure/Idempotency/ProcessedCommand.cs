namespace SubscriptionBilling.Infrastructure.Idempotency;

public sealed class ProcessedCommand
{
    public Guid IdempotencyKey { get; init; }
    public Guid Result { get; init; }
    public DateTime ProcessedAt { get; init; } = DateTime.UtcNow;
}