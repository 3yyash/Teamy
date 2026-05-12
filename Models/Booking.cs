namespace MVC.Models;

public class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int FieldId { get; set; }
    public Field Field { get; set; } = null!;

    public int? TeamId { get; set; }
    public Team? Team { get; set; }

    public DateTime DateTime { get; set; }

    public string Status { get; set; } = BookingStatuses.PendingPayment;

    public Payment? Payment { get; set; }
}
