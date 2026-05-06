using System.ComponentModel.DataAnnotations;
using MVC.Models;

namespace MVC.ViewModels;

public class CreateBookingViewModel
{
    [Required]
    public int FieldId { get; set; }

    [Required]
    public DateTime DateTime { get; set; } = DateTime.Now.Date.AddDays(1).AddHours(18);

    public List<Field> Fields { get; set; } = [];
}
