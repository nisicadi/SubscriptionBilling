using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Invoices.Events;
using SubscriptionBilling.Domain.Subscriptions;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Domain.Invoices;

public sealed class Invoice : AggregateRoot
{
    public Guid SubscriptionId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Money Amount { get; private set; } = null!;
    public InvoiceStatus Status { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? PaidAt { get; private set; }

    private Invoice() { } // EF Core

    private Invoice(Guid id, Guid subscriptionId, Guid customerId, Money amount, DateTime dueDate) : base(id)
    {
        SubscriptionId = subscriptionId;
        CustomerId = customerId;
        Amount = amount;
        Status = InvoiceStatus.Pending;
        DueDate = dueDate;
    }

    public static Invoice GenerateFor(Subscription subscription)
    {
        if (subscription.Status != SubscriptionStatus.Active)
            throw new DomainException("Cannot generate invoice for inactive subscription.");

        var invoice = new Invoice(
            Guid.NewGuid(),
            subscription.Id,
            subscription.CustomerId,
            subscription.Price,
            DateTime.UtcNow.AddDays(7));

        invoice.AddDomainEvent(new InvoiceGenerated(
            invoice.Id,
            invoice.SubscriptionId,
            invoice.Amount.Amount,
            invoice.Amount.Currency));

        return invoice;
    }

    public void Pay()
    {
        if (Status == InvoiceStatus.Paid)
            throw new DomainException("Invoice has already been paid.");

        Status = InvoiceStatus.Paid;
        PaidAt = DateTime.UtcNow;

        AddDomainEvent(new PaymentReceived(Id, PaidAt.Value));
    }
}
