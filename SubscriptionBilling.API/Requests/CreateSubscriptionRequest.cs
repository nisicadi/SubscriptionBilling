namespace SubscriptionBilling.API.Requests;

public sealed record CreateSubscriptionRequest(
    Guid CustomerId,
    Guid PlanId);
