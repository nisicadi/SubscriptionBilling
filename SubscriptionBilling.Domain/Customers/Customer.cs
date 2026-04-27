using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Customers.Events;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Domain.Customers;

public sealed class Customer : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private Customer() { } // EF Core

    private Customer(Guid id, string name, Email email) : base(id)
    {
        Name = name;
        Email = email;
        CreatedAt = DateTime.UtcNow;
    }

    public static Customer Create(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Customer name is required.");

        var customer = new Customer(Guid.NewGuid(), name, new Email(email));
        customer.AddDomainEvent(new CustomerCreated(customer.Id, customer.Email.Value));
        return customer;
    }
}