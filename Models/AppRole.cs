using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class AppRole
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string Name { get; set; } = string.Empty;
}
