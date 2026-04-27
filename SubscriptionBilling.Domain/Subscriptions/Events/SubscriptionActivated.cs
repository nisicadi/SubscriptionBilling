using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Subscriptions.Events;

public sealed record SubscriptionActivated(
    Guid SubscriptionId,
    Guid CustomerId,
    DateTime ActivatedAt) : IDomainEvent;