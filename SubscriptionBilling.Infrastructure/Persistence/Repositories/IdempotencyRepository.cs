using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Infrastructure.Persistence;

namespace SubscriptionBilling.Infrastructure.Idempotency;

public sealed class IdempotencyRepository : IIdempotencyRepository
{
    private readonly AppDbContext _context;

    public IdempotencyRepository(AppDbContext context) => _context = context;

    public async Task<Guid?> GetResultAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
        => await _context.ProcessedCommands
            .Where(x => x.IdempotencyKey == idempotencyKey)
            .Select(x => (Guid?)x.Result)
            .FirstOrDefaultAsync(cancellationToken);

    public Task MarkProcessedAsync(Guid idempotencyKey, Guid result, CancellationToken cancellationToken = default)
    {
        _context.ProcessedCommands.Add(new ProcessedCommand { IdempotencyKey = idempotencyKey, Result = result });
        return Task.CompletedTask;
    }
}
