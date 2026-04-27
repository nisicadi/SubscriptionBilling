using MediatR;

namespace SubscriptionBilling.Application.Invoices.PayInvoice;

public sealed record PayInvoiceCommand(Guid InvoiceId, Guid? IdempotencyKey = null) : IRequest;
