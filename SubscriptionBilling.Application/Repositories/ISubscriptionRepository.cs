using SubscriptionBilling.Domain.Subscriptions;

namespace SubscriptionBilling.Application.Repositories;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Subscription>> GetActiveDueForBillingAsync(DateTime asOf, CancellationToken cancellationToken = default);
    Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default);
}
