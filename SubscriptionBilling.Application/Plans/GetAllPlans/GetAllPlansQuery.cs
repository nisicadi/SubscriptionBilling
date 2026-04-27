using MediatR;
using SubscriptionBilling.Application.Plans.Dtos;

namespace SubscriptionBilling.Application.Plans.GetAllPlans;

public sealed record GetAllPlansQuery : IRequest<IReadOnlyList<PlanDto>>;
