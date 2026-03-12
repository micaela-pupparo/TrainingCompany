namespace TrainingCompany.Models;

public sealed class Booking : IEntity
{
    public Guid Id { get; }
    public Customer Customer { get; }
    public WorkshopSession Session { get; }
    public DateTime CreatedAtUtc { get; }
    public DateTime? CancelledAtUtc { get; private set; }
    public BookingStatus Status { get; private set; }
    public Money BasePrice { get; }
    public Money FinalPrice { get; private set; }
    public string? CancellationReason { get; private set; }
    public string? PaymentTransactionId { get; private set; }

    public Booking(Guid id, Customer customer, WorkshopSession session, Money basePrice)
    {
        Id = id;
        Customer = customer;
        Session = session;
        BasePrice = basePrice;
        FinalPrice = basePrice;
        CreatedAtUtc = DateTime.UtcNow;
        Status = BookingStatus.Pending;
    }

    public void ConfirmPrice(Money finalPrice)
    {
        FinalPrice = finalPrice;
        Status = BookingStatus.Confirmed;
    }

    public void MarkPaid(string transactionId)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
        {
            throw new ArgumentException("Transaction id is required.", nameof(transactionId));
        }

        PaymentTransactionId = transactionId;
        Status = BookingStatus.Paid;
    }

    public void Cancel(string reason)
    {
        if (Status == BookingStatus.Cancelled)
        {
            return;
        }

        CancellationReason = reason;
        CancelledAtUtc = DateTime.UtcNow;
        Status = BookingStatus.Cancelled;
    }
}
