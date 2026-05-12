using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "Confirmed";

    [MaxLength(30)]
    public string PaymentStatus { get; set; } = PaymentStatuses.Paid;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
