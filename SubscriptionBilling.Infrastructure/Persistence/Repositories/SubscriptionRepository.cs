using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Domain.Subscriptions;

namespace SubscriptionBilling.Infrastructure.Persistence.Repositories;

public sealed class SubscriptionRepository : ISubscriptionRepository
{
    private readonly AppDbContext _context;

    public SubscriptionRepository(AppDbContext context) => _context = context;

    public async Task<Subscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Subscriptions.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<Subscription>> GetActiveDueForBillingAsync(
        DateTime asOf, CancellationToken cancellationToken = default)
        => await _context.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active && s.NextBillingDate <= asOf)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default)
        => await _context.Subscriptions.AddAsync(subscription, cancellationToken);
}
