using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SubscriptionBilling.Infrastructure.Persistence;

namespace SubscriptionBilling.Infrastructure.Outbox;

public sealed class OutboxProcessor
{
    private readonly AppDbContext _context;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(AppDbContext context, ILogger<OutboxProcessor> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Execute(CancellationToken cancellationToken)
    {
        var messages = await _context.OutboxMessages
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            _logger.LogInformation("Processing outbox message {Id} of type {Type}",
                message.Id, message.EventType);
            message.ProcessedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
