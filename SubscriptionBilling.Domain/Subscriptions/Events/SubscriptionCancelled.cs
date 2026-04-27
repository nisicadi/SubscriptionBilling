using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Subscriptions.Events;

public sealed record SubscriptionCancelled(
    Guid SubscriptionId,
    Guid CustomerId,
    DateTime CancelledAt) : IDomainEvent;