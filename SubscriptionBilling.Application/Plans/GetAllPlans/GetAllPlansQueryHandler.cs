using MediatR;
using SubscriptionBilling.Application.Plans.Dtos;
using SubscriptionBilling.Application.Repositories;

namespace SubscriptionBilling.Application.Plans.GetAllPlans;

public sealed class GetAllPlansQueryHandler : IRequestHandler<GetAllPlansQuery, IReadOnlyList<PlanDto>>
{
    private readonly IPlanRepository _plans;

    public GetAllPlansQueryHandler(IPlanRepository plans)
    {
        _plans = plans;
    }

    public async Task<IReadOnlyList<PlanDto>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken)
    {
        var plans = await _plans.GetAllActiveAsync(cancellationToken);

        return plans.Select(p => new PlanDto(
            p.Id,
            p.Name,
            p.Price.Amount,
            p.Price.Currency,
            p.BillingCycle.ToString())).ToList();
    }
}
