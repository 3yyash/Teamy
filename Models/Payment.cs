namespace MVC.Models;

public class Payment
{
    public int Id { get; set; }

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Status { get; set; } = PaymentStatuses.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? PaidAt { get; set; }

    public string TransactionReference { get; set; } = string.Empty;

    public string ProviderResponse { get; set; } = string.Empty;
}
