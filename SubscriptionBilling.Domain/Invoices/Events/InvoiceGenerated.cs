using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Invoices.Events;

public sealed record InvoiceGenerated(
    Guid InvoiceId,
    Guid SubscriptionId,
    decimal Amount,
    string Currency) : IDomainEvent;