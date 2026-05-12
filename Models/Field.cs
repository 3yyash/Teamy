using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class Field
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Location { get; set; } = string.Empty;

    public decimal PricePerHour { get; set; }

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(40)]
    public string PricingTier { get; set; } = "Standard";

    [MaxLength(80)]
    public string TurfType { get; set; } = "Artificial turf";

    [MaxLength(80)]
    public string MatchType { get; set; } = "5-a-side";

    [MaxLength(300)]
    public string Facilities { get; set; } = string.Empty;

    public int OpeningHour { get; set; } = 16;
    public int ClosingHour { get; set; } = 23;
    public bool IsActive { get; set; } = true;

    public decimal Rating { get; set; } = 4.6m;
    public int ReviewsCount { get; set; } = 24;

    public int? OwnerId { get; set; }
    public User? Owner { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
