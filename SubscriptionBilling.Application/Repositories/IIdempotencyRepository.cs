namespace SubscriptionBilling.Application.Repositories;

public interface IIdempotencyRepository
{
    Task<Guid?> GetResultAsync(Guid idempotencyKey, CancellationToken cancellationToken = default);
    Task MarkProcessedAsync(Guid idempotencyKey, Guid result, CancellationToken cancellationToken = default);
}
