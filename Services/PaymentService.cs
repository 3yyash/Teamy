using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface IPaymentService
{
    Task<(bool Succeeded, string? Error, Payment? Payment)> PayAsync(int bookingId, int userId);
}

public class PaymentService : IPaymentService
{
    private readonly TeamyDbContext _context;

    public PaymentService(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Succeeded, string? Error, Payment? Payment)> PayAsync(int bookingId, int userId)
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

        var payment = booking.Payment ?? new Payment { BookingId = booking.Id };
        payment.Amount = booking.Field.PricePerHour;
        payment.Status = PaymentStatuses.Paid;
        booking.Status = BookingStatuses.Confirmed;

        if (booking.Payment is null)
        {
            _context.Payments.Add(payment);
        }

        await _context.SaveChangesAsync();
        return (true, null, payment);
    }
}
