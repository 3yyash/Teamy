using System.ComponentModel.DataAnnotations;
using MVC.Models;

namespace MVC.ViewModels;

public class StoreIndexViewModel
{
    public List<Product> Products { get; set; } = [];
    public List<ProductCategory> Categories { get; set; } = [];
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
}

public class CartItemViewModel
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Total => Price * Quantity;
}

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = [];
    public decimal Total => Items.Sum(item => item.Total);
}

public class CheckoutViewModel
{
    [Required, MaxLength(120)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Use a valid Egyptian mobile number like 01012345678."), MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    public CartViewModel Cart { get; set; } = new();
}

public class ProductUpsertViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(140)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int ProductCategoryId { get; set; }

    [Range(1, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public List<ProductCategory> Categories { get; set; } = [];
}

public class ProductReviewViewModel
{
    public int ProductId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required, MaxLength(500)]
    public string Comment { get; set; } = string.Empty;
}
