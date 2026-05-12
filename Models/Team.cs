using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class Team
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string LogoUrl { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public int MaxPlayers { get; set; } = 12;

    [MaxLength(120)]
    public string City { get; set; } = string.Empty;

    [MaxLength(80)]
    public string SportType { get; set; } = "Football";

    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    [MaxLength(40)]
    public string SkillLevel { get; set; } = "Intermediate";

    [MaxLength(180)]
    public string RecentActivity { get; set; } = "Looking for friendly matches this week.";

    public decimal Rating { get; set; } = 4.5m;
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }

    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<TeamInvite> Invites { get; set; } = new List<TeamInvite>();
}
