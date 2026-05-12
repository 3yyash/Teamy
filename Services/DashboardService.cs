using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;
using MVC.ViewModels;

namespace MVC.Services;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
    Task<OwnerDashboardViewModel> GetOwnerDashboardAsync(int ownerId);
}

public class DashboardService : IDashboardService
{
    private readonly TeamyDbContext _context;

    public DashboardService(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var payments = await _context.Payments.Include(p => p.Booking).ThenInclude(b => b.Field).ToListAsync();
        var orderRevenue = await _context.Orders.Where(o => o.PaymentStatus == PaymentStatuses.Paid).SumAsync(o => o.TotalAmount);
        var revenue = payments.Where(p => p.Status == PaymentStatuses.Paid).Sum(p => p.Amount) + orderRevenue;
        var bookings = await _context.Bookings.Include(b => b.User).Include(b => b.Field).Include(b => b.Payment).OrderByDescending(b => b.DateTime).Take(12).ToListAsync();
        var orders = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .Take(12)
            .ToListAsync();

        return new AdminDashboardViewModel
        {
            Stats =
            [
                new DashboardStat { Label = "Total users", Value = (await _context.Users.CountAsync()).ToString("N0"), Hint = "Players, owners, coaches, admins" },
                new DashboardStat { Label = "Fields", Value = (await _context.Fields.CountAsync()).ToString("N0"), Hint = "Active playground inventory" },
                new DashboardStat { Label = "Bookings", Value = (await _context.Bookings.CountAsync()).ToString("N0"), Hint = "All-time reservations" },
                new DashboardStat { Label = "Revenue", Value = $"{revenue:N0} EGP", Hint = "Paid booking value" },
                new DashboardStat { Label = "Teams", Value = (await _context.Teams.CountAsync()).ToString("N0"), Hint = "Community squads" },
                new DashboardStat { Label = "Orders", Value = (await _context.Orders.CountAsync()).ToString("N0"), Hint = "Store checkout flow" },
                new DashboardStat { Label = "Reviews", Value = (await _context.ProductReviews.CountAsync()).ToString("N0"), Hint = "Product feedback" }
            ],
            Users = await _context.Users.OrderBy(u => u.Name).ToListAsync(),
            Fields = await _context.Fields.Include(f => f.Owner).OrderBy(f => f.Name).ToListAsync(),
            Bookings = bookings,
            Teams = await _context.Teams.Include(t => t.Owner).Include(t => t.Members).ThenInclude(m => m.User).OrderBy(t => t.Name).ToListAsync(),
            Payments = payments.OrderByDescending(p => p.Id).Take(12).ToList(),
            Orders = orders,
            ProductReviews = await _context.ProductReviews.Include(r => r.User).Include(r => r.Product).OrderByDescending(r => r.CreatedAt).Take(12).ToListAsync(),
            Roles = await _context.AppRoles.OrderBy(r => r.Name).ToListAsync(),
            ActivityLogs = await _context.ActivityLogs.Include(l => l.User).OrderByDescending(l => l.CreatedAt).Take(12).ToListAsync(),
            BookingStatusChart = await _context.Bookings.GroupBy(b => b.Status).Select(g => new ChartPoint { Label = g.Key, Value = g.Count() }).ToListAsync(),
            RevenueChart = payments
                .Where(p => p.Status == PaymentStatuses.Paid)
                .GroupBy(p => p.Booking.DateTime.Date)
                .OrderBy(g => g.Key)
                .Take(7)
                .Select(g => new ChartPoint { Label = g.Key.ToString("MMM d"), Value = g.Sum(p => p.Amount) })
                .ToList()
        };
    }

    public async Task<OwnerDashboardViewModel> GetOwnerDashboardAsync(int ownerId)
    {
        var fields = await _context.Fields.Include(f => f.Bookings).Where(f => f.OwnerId == ownerId).OrderBy(f => f.Name).ToListAsync();
        var fieldIds = fields.Select(f => f.Id).ToList();
        var bookings = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Field)
            .Include(b => b.Payment)
            .Where(b => fieldIds.Contains(b.FieldId))
            .OrderByDescending(b => b.DateTime)
            .ToListAsync();
        var payments = bookings.Where(b => b.Payment is not null).Select(b => b.Payment!).ToList();
        var revenue = payments.Where(p => p.Status == PaymentStatuses.Paid).Sum(p => p.Amount);
        var mostBookedFieldId = bookings.GroupBy(b => b.FieldId).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();

        return new OwnerDashboardViewModel
        {
            Stats =
            [
                new DashboardStat { Label = "My fields", Value = fields.Count.ToString("N0"), Hint = "Owned playgrounds" },
                new DashboardStat { Label = "Bookings", Value = bookings.Count.ToString("N0"), Hint = "Reservations on your fields" },
                new DashboardStat { Label = "Revenue", Value = $"{revenue:N0} EGP", Hint = "Confirmed payments" },
                new DashboardStat { Label = "Pending", Value = bookings.Count(b => b.Status == BookingStatuses.PendingPayment).ToString("N0"), Hint = "Need action or payment" },
                new DashboardStat { Label = "Reviews", Value = fields.Sum(f => f.ReviewsCount).ToString("N0"), Hint = "Across owned fields" },
                new DashboardStat { Label = "Avg rating", Value = fields.Any() ? fields.Average(f => f.Rating).ToString("0.0") : "0.0", Hint = "Across owned fields" }
            ],
            Fields = fields,
            Bookings = bookings.Take(16).ToList(),
            Payments = payments.OrderByDescending(p => p.Id).Take(12).ToList(),
            MostBookedField = fields.FirstOrDefault(f => f.Id == mostBookedFieldId),
            PendingBookings = bookings.Count(b => b.Status == BookingStatuses.PendingPayment),
            ReviewsCount = fields.Sum(f => f.ReviewsCount),
            PeakHours = bookings
                .GroupBy(b => b.DateTime.Hour)
                .OrderByDescending(g => g.Count())
                .Take(6)
                .OrderBy(g => g.Key)
                .Select(g => new ChartPoint { Label = $"{g.Key:00}:00", Value = g.Count() })
                .ToList()
        };
    }
}
