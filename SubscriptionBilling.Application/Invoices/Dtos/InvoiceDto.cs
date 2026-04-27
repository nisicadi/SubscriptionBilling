namespace SubscriptionBilling.Application.Invoices.Dtos;

public sealed record InvoiceDto(
    Guid InvoiceId,
    Guid SubscriptionId,
    decimal Amount,
    string Currency,
    string Status,
    DateTime DueDate,
    DateTime? PaidAt);