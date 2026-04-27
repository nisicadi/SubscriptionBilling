using MediatR;

namespace SubscriptionBilling.Application.Subscriptions.CancelSubscription;

public sealed record CancelSubscriptionCommand(Guid SubscriptionId) : IRequest;
