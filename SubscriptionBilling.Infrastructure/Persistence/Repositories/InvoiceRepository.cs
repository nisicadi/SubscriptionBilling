using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Domain.Invoices;

namespace SubscriptionBilling.Infrastructure.Persistence.Repositories;

public sealed class InvoiceRepository : IInvoiceRepository
{
    private readonly AppDbContext _context;

    public InvoiceRepository(AppDbContext context) => _context = context;

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Invoices.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<Invoice>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken = default)
        => await _context.Invoices
            .Where(i => i.CustomerId == customerId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default)
        => await _context.Invoices.AddAsync(invoice, cancellationToken);
}
