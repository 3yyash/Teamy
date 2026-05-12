using System.ComponentModel.DataAnnotations;
using MVC.Models;

namespace MVC.ViewModels;

public class CreateTeamViewModel
{
    [Required, MaxLength(100)]
    [MinLength(3, ErrorMessage = "Team name must be at least 3 characters.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string LogoUrl { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(5, 30)]
    public int MaxPlayers { get; set; } = 12;

    [Required, MaxLength(120)]
    public string City { get; set; } = "Cairo";

    [Required, MaxLength(40)]
    public string SkillLevel { get; set; } = "Intermediate";

    [Required, MaxLength(80)]
    public string SportType { get; set; } = "Football";

    public IFormFile? LogoFile { get; set; }
}

public class TeamInviteViewModel
{
    public int TeamId { get; set; }

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;
}

public class TeamDetailsViewModel
{
    public Team Team { get; set; } = null!;
    public bool IsCaptain { get; set; }
    public bool IsMember { get; set; }
    public List<Booking> BookingHistory { get; set; } = [];
    public TeamInviteViewModel Invite { get; set; } = new();
}
