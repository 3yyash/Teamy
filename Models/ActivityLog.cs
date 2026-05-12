using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class ActivityLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    [Required, MaxLength(80)]
    public string Area { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Details { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
