using System.ComponentModel.DataAnnotations;

namespace MVC.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(140)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int ProductCategoryId { get; set; }
    public ProductCategory ProductCategory { get; set; } = null!;

    public decimal Price { get; set; }
    public int StockQuantity { get; set; }

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public decimal Rating { get; set; } = 4.5m;

    public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
}
