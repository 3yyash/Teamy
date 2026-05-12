using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class FieldAvailability
{
    public int Id { get; set; }

    public int FieldId { get; set; }
    public Field Field { get; set; } = null!;

    public DateTime Date { get; set; }
    public int StartHour { get; set; }
    public int EndHour { get; set; }

    [MaxLength(200)]
    public string Reason { get; set; } = "Unavailable";
}
