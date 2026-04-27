namespace SubscriptionBilling.Application.Plans.Dtos;

public sealed record PlanDto(
    Guid Id,
    string Name,
    decimal Price,
    string Currency,
    string BillingCycle);
