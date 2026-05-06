using MVC.Models;

namespace MVC.ViewModels;

public class HomeIndexViewModel
{
    public List<Field> FeaturedFields { get; set; } = [];
    public List<Team> Teams { get; set; } = [];
    public List<Coach> Coaches { get; set; } = [];
    public List<Booking> UpcomingBookings { get; set; } = [];
    public int FieldCount { get; set; }
    public int TeamCount { get; set; }
    public int BookingCount { get; set; }
    public int CoachCount { get; set; }
}
