namespace SubscriptionBilling.Domain.Common;

public abstract class Entity
{
    protected Entity(Guid id)
    {
        Id = id;
    }

    protected Entity()
    {
    } // EF Core

    public Guid Id { get; protected set; }
}