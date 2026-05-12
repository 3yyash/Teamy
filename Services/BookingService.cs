using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface IBookingService
{
    Task<List<Booking>> GetUserBookingsAsync(int userId);
    Task<List<Booking>> GetUpcomingBookingsAsync(int count);
    Task<int> CountAsync();
    Task<Booking?> GetBookingAsync(int id);
    Task<bool> IsAvailableAsync(int fieldId, DateTime dateTime);
    Task<(bool Succeeded, string? Error, Booking? Booking)> CreateBookingAsync(int userId, int fieldId, DateTime dateTime, int? teamId = null);
}

public class BookingService : IBookingService
{
    private readonly TeamyDbContext _context;

    public BookingService(TeamyDbContext context)
    {
        _context = context;
    }

    public Task<List<Booking>> GetUserBookingsAsync(int userId)
    {
        return _context.Bookings
            .Include(booking => booking.Field)
            .Include(booking => booking.Payment)
            .Where(booking => booking.UserId == userId)
            .OrderByDescending(booking => booking.DateTime)
            .ToListAsync();
    }

    public Task<List<Booking>> GetUpcomingBookingsAsync(int count)
    {
        return _context.Bookings
            .Include(booking => booking.Field)
            .Include(booking => booking.User)
            .Where(booking => booking.DateTime >= DateTime.Today)
            .OrderBy(booking => booking.DateTime)
            .Take(count)
            .ToListAsync();
    }

    public Task<int> CountAsync()
    {
        return _context.Bookings.CountAsync();
    }

    public Task<Booking?> GetBookingAsync(int id)
    {
        return _context.Bookings
            .Include(booking => booking.Field)
            .Include(booking => booking.Payment)
            .FirstOrDefaultAsync(booking => booking.Id == id);
    }

    public async Task<bool> IsAvailableAsync(int fieldId, DateTime dateTime)
    {
        var field = await _context.Fields.FindAsync(fieldId);
        if (field is null || !field.IsActive || dateTime.Hour < field.OpeningHour || dateTime.Hour >= field.ClosingHour)
        {
            return false;
        }

        var isBlocked = await _context.FieldAvailabilities.AnyAsync(slot =>
            slot.FieldId == fieldId &&
            slot.Date.Date == dateTime.Date &&
            dateTime.Hour >= slot.StartHour &&
            dateTime.Hour < slot.EndHour);

        if (isBlocked)
        {
            return false;
        }

        return !await _context.Bookings.AnyAsync(booking =>
            booking.FieldId == fieldId &&
            booking.DateTime == dateTime &&
            booking.Status != BookingStatuses.Cancelled);
    }

    public async Task<(bool Succeeded, string? Error, Booking? Booking)> CreateBookingAsync(int userId, int fieldId, DateTime dateTime, int? teamId = null)
    {
        var field = await _context.Fields.FindAsync(fieldId);
        if (field is null)
        {
            return (false, "Field was not found.", null);
        }

        if (dateTime <= DateTime.Now)
        {
            return (false, "Please choose a future time.", null);
        }

        if (!await IsAvailableAsync(fieldId, dateTime))
        {
            return (false, "This field is already booked at that time.", null);
        }

        var booking = new Booking
        {
            UserId = userId,
            FieldId = fieldId,
            TeamId = teamId,
            DateTime = dateTime,
            Status = BookingStatuses.PendingPayment
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return (true, null, booking);
    }
}
