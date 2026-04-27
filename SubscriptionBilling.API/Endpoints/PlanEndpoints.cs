using MediatR;
using SubscriptionBilling.Application.Plans.GetAllPlans;

namespace SubscriptionBilling.API.Endpoints;

public static class PlanEndpoints
{
    public static void MapPlanEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/plans");

        group.MapGet("/", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var plans = await sender.Send(new GetAllPlansQuery(), cancellationToken);
            return Results.Ok(plans);
        });
    }
}
