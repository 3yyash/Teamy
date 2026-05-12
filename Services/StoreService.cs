using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;
using MVC.ViewModels;

namespace MVC.Services;

public interface IStoreService
{
    Task<StoreIndexViewModel> GetStoreAsync(string? search, int? categoryId);
    Task<Product?> GetProductAsync(int id);
    Task<List<Product>> GetRelatedProductsAsync(int productId, int count = 4);
    Task<ProductUpsertViewModel> GetProductEditorAsync(int? id);
    Task SaveProductAsync(ProductUpsertViewModel model);
    Task<CartViewModel> GetCartAsync(ISession session);
    Task AddToCartAsync(ISession session, int productId, int quantity);
    void UpdateCart(ISession session, int productId, int quantity);
    void RemoveFromCart(ISession session, int productId);
    Task<Order> CheckoutAsync(ISession session, int userId, CheckoutViewModel model);
    Task AddReviewAsync(int productId, int userId, int rating, string comment);
}

public class StoreService : IStoreService
{
    private const string CartKey = "TeamyCart";
    private readonly TeamyDbContext _context;

    public StoreService(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task<StoreIndexViewModel> GetStoreAsync(string? search, int? categoryId)
    {
        var query = _context.Products.Include(p => p.ProductCategory).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
        }
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.ProductCategoryId == categoryId.Value);
        }

        return new StoreIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            Products = await query.OrderBy(p => p.Name).ToListAsync(),
            Categories = await _context.ProductCategories.OrderBy(c => c.Name).ToListAsync()
        };
    }

    public Task<Product?> GetProductAsync(int id)
    {
        return _context.Products.Include(p => p.ProductCategory).Include(p => p.Reviews).ThenInclude(r => r.User).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Product>> GetRelatedProductsAsync(int productId, int count = 4)
    {
        var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null)
        {
            return [];
        }

        return await _context.Products
            .Include(p => p.ProductCategory)
            .Where(p => p.Id != productId && p.IsActive && p.ProductCategoryId == product.ProductCategoryId)
            .OrderByDescending(p => p.Rating)
            .ThenBy(p => p.Price)
            .Take(count)
            .ToListAsync();
    }

    public async Task<ProductUpsertViewModel> GetProductEditorAsync(int? id)
    {
        var categories = await _context.ProductCategories.OrderBy(c => c.Name).ToListAsync();
        if (!id.HasValue)
        {
            return new ProductUpsertViewModel { Categories = categories, ProductCategoryId = categories.FirstOrDefault()?.Id ?? 0 };
        }

        var product = await _context.Products.FindAsync(id.Value) ?? throw new InvalidOperationException("Product not found.");
        return new ProductUpsertViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            ProductCategoryId = product.ProductCategoryId,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive,
            Categories = categories
        };
    }

    public async Task SaveProductAsync(ProductUpsertViewModel model)
    {
        var product = model.Id == 0 ? new Product() : await _context.Products.FindAsync(model.Id) ?? throw new InvalidOperationException("Product not found.");
        product.Name = model.Name;
        product.Description = model.Description;
        product.ProductCategoryId = model.ProductCategoryId;
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? "/images/img_1.jpg" : model.ImageUrl;
        product.IsActive = model.IsActive;
        if (model.Id == 0)
        {
            product.Rating = 4.5m;
            _context.Products.Add(product);
        }
        await _context.SaveChangesAsync();
    }

    public async Task<CartViewModel> GetCartAsync(ISession session)
    {
        var cart = ReadCart(session);
        var productIds = cart.Keys.ToList();
        var products = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
        return new CartViewModel
        {
            Items = products.Select(p => new CartItemViewModel
            {
                ProductId = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Quantity = cart[p.Id]
            }).ToList()
        };
    }

    public async Task AddToCartAsync(ISession session, int productId, int quantity)
    {
        if (!await _context.Products.AnyAsync(p => p.Id == productId && p.IsActive && p.StockQuantity > 0))
        {
            return;
        }

        var cart = ReadCart(session);
        cart[productId] = cart.TryGetValue(productId, out var existing) ? existing + quantity : quantity;
        WriteCart(session, cart);
    }

    public void UpdateCart(ISession session, int productId, int quantity)
    {
        var cart = ReadCart(session);
        if (quantity <= 0)
        {
            cart.Remove(productId);
        }
        else
        {
            cart[productId] = quantity;
        }
        WriteCart(session, cart);
    }

    public void RemoveFromCart(ISession session, int productId)
    {
        var cart = ReadCart(session);
        cart.Remove(productId);
        WriteCart(session, cart);
    }

    public async Task<Order> CheckoutAsync(ISession session, int userId, CheckoutViewModel model)
    {
        var cart = await GetCartAsync(session);
        if (!cart.Items.Any())
        {
            throw new InvalidOperationException("Cart is empty.");
        }

        var order = new Order
        {
            UserId = userId,
            CustomerName = model.CustomerName,
            Phone = model.Phone,
            Address = model.Address,
            TotalAmount = cart.Total
        };

        foreach (var item in cart.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId) ?? throw new InvalidOperationException("Product not found.");
            product.StockQuantity = Math.Max(0, product.StockQuantity - item.Quantity);
            order.Items.Add(new OrderItem { ProductId = item.ProductId, Quantity = item.Quantity, UnitPrice = item.Price });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        session.Remove(CartKey);
        return order;
    }

    public async Task AddReviewAsync(int productId, int userId, int rating, string comment)
    {
        if (!await _context.Products.AnyAsync(p => p.Id == productId && p.IsActive))
        {
            throw new InvalidOperationException("Product not found.");
        }

        var review = await _context.ProductReviews.FirstOrDefaultAsync(r => r.ProductId == productId && r.UserId == userId);
        if (review is null)
        {
            review = new ProductReview { ProductId = productId, UserId = userId };
            _context.ProductReviews.Add(review);
        }

        review.Rating = rating;
        review.Comment = comment;
        review.CreatedAt = DateTime.Now;

        var ratings = await _context.ProductReviews.Where(r => r.ProductId == productId && r.Id != review.Id).Select(r => r.Rating).ToListAsync();
        ratings.Add(rating);
        var product = await _context.Products.FindAsync(productId);
        if (product is not null)
        {
            product.Rating = Math.Round((decimal)ratings.Average(), 1);
        }

        await _context.SaveChangesAsync();
    }

    private static Dictionary<int, int> ReadCart(ISession session)
    {
        var json = session.GetString(CartKey);
        return string.IsNullOrWhiteSpace(json)
            ? new Dictionary<int, int>()
            : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
    }

    private static void WriteCart(ISession session, Dictionary<int, int> cart)
    {
        session.SetString(CartKey, JsonSerializer.Serialize(cart));
    }
}
