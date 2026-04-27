using MediatR;
using SubscriptionBilling.Application.Invoices.Dtos;
using SubscriptionBilling.Application.Repositories;

namespace SubscriptionBilling.Application.Invoices.GetInvoicesByCustomer;

public sealed class GetInvoicesByCustomerQueryHandler
    : IRequestHandler<GetInvoicesByCustomerQuery, IReadOnlyList<InvoiceDto>>
{
    private readonly IInvoiceRepository _invoices;

    public GetInvoicesByCustomerQueryHandler(IInvoiceRepository invoices)
    {
        _invoices = invoices;
    }

    public async Task<IReadOnlyList<InvoiceDto>> Handle(
        GetInvoicesByCustomerQuery query, CancellationToken cancellationToken)
    {
        var invoices = await _invoices.GetByCustomerIdAsync(query.CustomerId, cancellationToken);

        return invoices.Select(i => new InvoiceDto(
            i.Id,
            i.SubscriptionId,
            i.Amount.Amount,
            i.Amount.Currency,
            i.Status.ToString(),
            i.DueDate,
            i.PaidAt)).ToList();
    }
}
