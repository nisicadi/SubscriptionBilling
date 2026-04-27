using SubscriptionBilling.Domain.Plans;

namespace SubscriptionBilling.Application.Repositories;

public interface IPlanRepository
{
    Task<Plan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Plan>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
