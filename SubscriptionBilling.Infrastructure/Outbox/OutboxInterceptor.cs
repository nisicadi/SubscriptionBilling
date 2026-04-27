using System.Text.Json;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Infrastructure.Persistence;

namespace SubscriptionBilling.Infrastructure.Outbox;

public sealed class OutboxInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is AppDbContext context)
            SerializeEventsToOutbox(context);

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void SerializeEventsToOutbox(AppDbContext context)
    {
        var aggregates = context.ChangeTracker
            .Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        foreach (var aggregate in aggregates)
        {
            foreach (var @event in aggregate.DomainEvents)
            {
                context.OutboxMessages.Add(new OutboxMessage
                {
                    EventType = @event.GetType().Name,
                    Payload = JsonSerializer.Serialize(@event, @event.GetType())
                });
            }

            aggregate.ClearDomainEvents();
        }
    }
}
