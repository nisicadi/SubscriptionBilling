using MediatR;

namespace SubscriptionBilling.Application.Subscriptions.CreateSubscription;

public sealed record CreateSubscriptionCommand(
    Guid CustomerId,
    Guid PlanId,
    Guid? IdempotencyKey = null) : IRequest<Guid>;
