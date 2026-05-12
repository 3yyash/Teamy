using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface IPaymentService
{
    Task<(bool Succeeded, string? Error, Payment? Payment)> PayAsync(int bookingId, int userId, string cardNumber, string cardholderName);
}

public class PaymentService : IPaymentService
{
    private readonly TeamyDbContext _context;

    public PaymentService(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Succeeded, string? Error, Payment? Payment)> PayAsync(int bookingId, int userId, string cardNumber, string cardholderName)
    {
        var booking = await _context.Bookings
            .Include(b => b.Field)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

        if (booking is null)
        {
            return (false, "Booking was not found.", null);
        }

        if (booking.Payment?.Status == PaymentStatuses.Paid)
        {
            return (false, "This booking is already paid.", booking.Payment);
        }

        var cleanCard = new string(cardNumber.Where(char.IsDigit).ToArray());
        if (cleanCard.Length != 16)
        {
            return (false, "Card number must contain 16 digits.", booking.Payment);
        }

        var approved = cleanCard[^1] != '0';
        var payment = booking.Payment ?? new Payment { BookingId = booking.Id };
        payment.Amount = booking.Field.PricePerHour;
        payment.Status = approved ? PaymentStatuses.Paid : PaymentStatuses.Failed;
        payment.TransactionReference = $"TMY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
        payment.ProviderResponse = approved
            ? $"{{\"provider\":\"Teamy Visa Simulator\",\"approved\":true,\"cardholder\":\"{cardholderName}\",\"last4\":\"{cleanCard[^4..]}\"}}"
            : $"{{\"provider\":\"Teamy Visa Simulator\",\"approved\":false,\"reason\":\"Issuer declined\",\"last4\":\"{cleanCard[^4..]}\"}}";
        payment.PaidAt = approved ? DateTime.Now : null;
        booking.Status = approved ? BookingStatuses.Confirmed : BookingStatuses.PendingPayment;

        if (booking.Payment is null)
        {
            _context.Payments.Add(payment);
        }

        await _context.SaveChangesAsync();
        return approved ? (true, null, payment) : (false, "Your bank declined this simulated card. Try another card number.", payment);
    }
}
