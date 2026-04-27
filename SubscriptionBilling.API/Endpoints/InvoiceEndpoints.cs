using MediatR;
using SubscriptionBilling.Application.Invoices.GetInvoicesByCustomer;
using SubscriptionBilling.Application.Invoices.PayInvoice;

namespace SubscriptionBilling.API.Endpoints;

public static class InvoiceEndpoints
{
    public static void MapInvoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");

        group.MapPost("/invoices/{id:guid}/pay", async (
            Guid id,
            HttpContext http,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            Guid? idempotencyKey = http.Request.Headers.TryGetValue("Idempotency-Key", out var key)
                                   && Guid.TryParse(key, out var parsed) ? parsed : null;

            await sender.Send(new PayInvoiceCommand(id, idempotencyKey), cancellationToken);
            return Results.NoContent();
        });

        group.MapGet("/customers/{customerId:guid}/invoices", async (
            Guid customerId,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetInvoicesByCustomerQuery(customerId), cancellationToken);
            return Results.Ok(result);
        });
    }
}
