using MediatR;
using SubscriptionBilling.API.Requests;
using SubscriptionBilling.Application.Subscriptions.CancelSubscription;
using SubscriptionBilling.Application.Subscriptions.CreateSubscription;

namespace SubscriptionBilling.API.Endpoints;

public static class SubscriptionEndpoints
{
    public static void MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/subscriptions");

        group.MapPost("/", async (
            CreateSubscriptionRequest req,
            HttpContext http,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Guid? idempotencyKey = http.Request.Headers.TryGetValue("Idempotency-Key", out var key)
                                   && Guid.TryParse(key, out var parsed) ? parsed : null;

            var id = await sender.Send(new CreateSubscriptionCommand(
                req.CustomerId,
                req.PlanId,
                idempotencyKey), cancellationToken);
            return Results.Created((string?)null, new { id });
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            await sender.Send(new CancelSubscriptionCommand(id), cancellationToken);
            return Results.NoContent();
        });
    }
}
