using System.ComponentModel.DataAnnotations;

namespace MVC.ViewModels;

public class CreateTeamViewModel
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
