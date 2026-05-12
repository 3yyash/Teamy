using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class TeamInvite
{
    public int Id { get; set; }

    public int TeamId { get; set; }
    public Team Team { get; set; } = null!;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    public int InvitedByUserId { get; set; }
    public User InvitedByUser { get; set; } = null!;

    [MaxLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
