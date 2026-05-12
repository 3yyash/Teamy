using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class ProductAdminController : Controller
{
    private readonly IStoreService _storeService;
    private readonly ICurrentUserService _currentUser;

    public ProductAdminController(IStoreService storeService, ICurrentUserService currentUser)
    {
        _storeService = storeService;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        if (!_currentUser.IsInRole(UserRoles.Admin))
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(await _storeService.GetStoreAsync(search, categoryId));
    }

    public async Task<IActionResult> Create()
    {
        if (!_currentUser.IsInRole(UserRoles.Admin))
        {
            return RedirectToAction("Login", "Auth");
        }

        return View("Edit", await _storeService.GetProductEditorAsync(null));
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!_currentUser.IsInRole(UserRoles.Admin))
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(await _storeService.GetProductEditorAsync(id));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductUpsertViewModel model)
    {
        if (!_currentUser.IsInRole(UserRoles.Admin))
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            model.Categories = (await _storeService.GetStoreAsync(null, null)).Categories;
            return View(model);
        }

        await _storeService.SaveProductAsync(model);
        TempData["Toast"] = "Product saved.";
        return RedirectToAction(nameof(Index));
    }
}
