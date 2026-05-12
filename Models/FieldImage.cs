using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class FieldImage
{
    public int Id { get; set; }

    public int FieldId { get; set; }
    public Field Field { get; set; } = null!;

    [Required, MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;
}
