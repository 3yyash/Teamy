using System.ComponentModel.DataAnnotations;
using MVC.Models;

namespace MVC.ViewModels;

public class PaymentCardViewModel
{
    public int BookingId { get; set; }
    public Booking? Booking { get; set; }

    [Required, RegularExpression(@"^\d{4}\s?\d{4}\s?\d{4}\s?\d{4}$", ErrorMessage = "Enter a valid 16-digit card number.")]
    public string CardNumber { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string CardholderName { get; set; } = string.Empty;

    [Required, RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Use MM/YY format.")]
    public string Expiry { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits.")]
    public string Cvv { get; set; } = string.Empty;

    public decimal Amount => Booking?.Field.PricePerHour ?? 0;
}
