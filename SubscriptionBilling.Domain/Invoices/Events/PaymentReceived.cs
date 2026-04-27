using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Invoices.Events;

public sealed record PaymentReceived(
    Guid InvoiceId,
    DateTime PaidAt) : IDomainEvent;