using MediatR;
using SubscriptionBilling.Application.Invoices.Dtos;

namespace SubscriptionBilling.Application.Invoices.GetInvoicesByCustomer;

public sealed record GetInvoicesByCustomerQuery(Guid CustomerId) : IRequest<IReadOnlyList<InvoiceDto>>;
