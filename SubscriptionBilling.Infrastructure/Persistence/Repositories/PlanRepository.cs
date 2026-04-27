using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Domain.Plans;

namespace SubscriptionBilling.Infrastructure.Persistence.Repositories;

public sealed class PlanRepository : IPlanRepository
{
    private readonly AppDbContext _context;

    public PlanRepository(AppDbContext context) => _context = context;

    public async Task<Plan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Plans.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<Plan>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        => await _context.Plans
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken);
}
