using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Common.Exceptions;
using SubscriptionBilling.Application.Repositories;

namespace SubscriptionBilling.Application.Invoices.PayInvoice;

public sealed class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand>
{
    private readonly IInvoiceRepository _invoices;
    private readonly IIdempotencyRepository _idempotency;
    private readonly IUnitOfWork _unitOfWork;

    public PayInvoiceCommandHandler(
        IInvoiceRepository invoices,
        IIdempotencyRepository idempotency,
        IUnitOfWork unitOfWork)
    {
        _invoices = invoices;
        _idempotency = idempotency;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(PayInvoiceCommand command, CancellationToken cancellationToken)
    {
        if (command.IdempotencyKey.HasValue &&
            await _idempotency.GetResultAsync(command.IdempotencyKey.Value, cancellationToken) != null)
            return;

        var invoice = await _invoices.GetByIdAsync(command.InvoiceId, cancellationToken)
                      ?? throw new NotFoundException($"Invoice {command.InvoiceId} not found.");

        invoice.Pay();

        if (command.IdempotencyKey.HasValue)
            await _idempotency.MarkProcessedAsync(command.IdempotencyKey.Value, Guid.Empty, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
