using System.ComponentModel.DataAnnotations;
using MVC.Models;

namespace MVC.ViewModels;

public class DashboardStat
{
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Hint { get; set; } = string.Empty;
}

public class AdminDashboardViewModel
{
    public List<DashboardStat> Stats { get; set; } = [];
    public List<User> Users { get; set; } = [];
    public List<Field> Fields { get; set; } = [];
    public List<Booking> Bookings { get; set; } = [];
    public List<Team> Teams { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
    public List<AppRole> Roles { get; set; } = [];
    public List<ActivityLog> ActivityLogs { get; set; } = [];
    public List<ChartPoint> BookingStatusChart { get; set; } = [];
    public List<ChartPoint> RevenueChart { get; set; } = [];
}

public class OwnerDashboardViewModel
{
    public List<DashboardStat> Stats { get; set; } = [];
    public List<Field> Fields { get; set; } = [];
    public List<Booking> Bookings { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
    public List<ChartPoint> PeakHours { get; set; } = [];
}

public class ChartPoint
{
    public string Label { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class UserEditViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Role { get; set; } = UserRoles.Player;

    public bool IsSuspended { get; set; }
}

public class FieldUpsertViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Location { get; set; } = string.Empty;

    [Range(1, 100000)]
    public decimal PricePerHour { get; set; }

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public IFormFile? ImageFile { get; set; }

    [MaxLength(40)]
    public string PricingTier { get; set; } = "Standard";

    [MaxLength(80)]
    public string TurfType { get; set; } = "Artificial turf";

    [MaxLength(80)]
    public string MatchType { get; set; } = "5-a-side";

    [MaxLength(300)]
    public string Facilities { get; set; } = string.Empty;

    [Range(0, 23)]
    public int OpeningHour { get; set; } = 16;

    [Range(1, 24)]
    public int ClosingHour { get; set; } = 23;

    public bool IsActive { get; set; } = true;
}
