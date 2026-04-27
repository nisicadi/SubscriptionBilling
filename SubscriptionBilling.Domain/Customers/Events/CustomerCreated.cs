using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Customers.Events;

public sealed record CustomerCreated(Guid CustomerId, string Email) : IDomainEvent;