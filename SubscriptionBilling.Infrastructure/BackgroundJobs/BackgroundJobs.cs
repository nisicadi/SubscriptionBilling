using Microsoft.Extensions.Logging;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Domain.Invoices;

namespace SubscriptionBilling.Infrastructure.BackgroundJobs;

public sealed class BillingCycleJob
{
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IInvoiceRepository _invoices;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BillingCycleJob> _logger;

    public BillingCycleJob(
        ISubscriptionRepository subscriptions,
        IInvoiceRepository invoices,
        IUnitOfWork unitOfWork,
        ILogger<BillingCycleJob> logger)
    {
        _subscriptions = subscriptions;
        _invoices = invoices;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Execute(CancellationToken cancellationToken)
    {
        var due = await _subscriptions.GetActiveDueForBillingAsync(DateTime.UtcNow, cancellationToken);

        foreach (var subscription in due)
        {
            var invoice = Invoice.GenerateFor(subscription);
            subscription.AdvanceBillingDate();
            await _invoices.AddAsync(invoice, cancellationToken);
            _logger.LogInformation("Generated invoice for subscription {Id}", subscription.Id);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
