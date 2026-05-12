using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class StoreController : Controller
{
    private readonly IStoreService _storeService;
    private readonly ICurrentUserService _currentUser;

    public StoreController(IStoreService storeService, ICurrentUserService currentUser)
    {
        _storeService = storeService;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        return View(await _storeService.GetStoreAsync(search, categoryId));
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _storeService.GetProductAsync(id);
        ViewBag.RelatedProducts = await _storeService.GetRelatedProductsAsync(id);
        ViewBag.Review = new ProductReviewViewModel { ProductId = id };
        return product is null ? NotFound() : View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(ProductReviewViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            TempData["Toast"] = "Add a rating and a short review.";
            return RedirectToAction(nameof(Details), new { id = model.ProductId });
        }

        await _storeService.AddReviewAsync(model.ProductId, _currentUser.UserId.Value, model.Rating, model.Comment);
        TempData["Toast"] = "Thanks for reviewing this product.";
        return RedirectToAction(nameof(Details), new { id = model.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        await _storeService.AddToCartAsync(HttpContext.Session, productId, quantity);
        TempData["Toast"] = "Product added to cart.";
        return RedirectToAction(nameof(Cart));
    }

    public async Task<IActionResult> Cart()
    {
        return View(await _storeService.GetCartAsync(HttpContext.Session));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateCart(int productId, int quantity)
    {
        _storeService.UpdateCart(HttpContext.Session, productId, quantity);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int productId)
    {
        _storeService.RemoveFromCart(HttpContext.Session, productId);
        return RedirectToAction(nameof(Cart));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        if (!_currentUser.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(new CheckoutViewModel { Cart = await _storeService.GetCartAsync(HttpContext.Session) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        model.Cart = await _storeService.GetCartAsync(HttpContext.Session);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var order = await _storeService.CheckoutAsync(HttpContext.Session, _currentUser.UserId.Value, model);
        TempData["Toast"] = "Order confirmed successfully.";
        return RedirectToAction(nameof(OrderConfirmation), new { id = order.Id });
    }

    public IActionResult OrderConfirmation(int id)
    {
        ViewBag.OrderId = id;
        return View();
    }
}
