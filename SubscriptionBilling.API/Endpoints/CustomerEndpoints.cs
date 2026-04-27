using MediatR;
using SubscriptionBilling.API.Requests;
using SubscriptionBilling.Application.Customers.CreateCustomer;

namespace SubscriptionBilling.API.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers");

        group.MapPost("/", async (
            CreateCustomerRequest req,
            HttpContext http,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Guid? idempotencyKey = http.Request.Headers.TryGetValue("Idempotency-Key", out var key)
                                   && Guid.TryParse(key, out var parsed) ? parsed : null;

            var id = await sender.Send(
                new CreateCustomerCommand(req.Name, req.Email, idempotencyKey), cancellationToken);
            return Results.Created((string?)null, new { id });
        });
    }
}
