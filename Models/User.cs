using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ProfileImageUrl { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Position { get; set; } = "Player";

    public decimal Rating { get; set; } = 4.5m;

    [MaxLength(120)]
    public string? GoogleSubject { get; set; }

    [Required, MaxLength(30)]
    public string Role { get; set; } = UserRoles.Player;

    public bool IsSuspended { get; set; }

    public ICollection<Team> OwnedTeams { get; set; } = new List<Team>();
    public ICollection<TeamMember> TeamMemberships { get; set; } = new List<TeamMember>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public Coach? CoachProfile { get; set; }
}
