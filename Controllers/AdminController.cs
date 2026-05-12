using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class AdminController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly IManagementService _managementService;
    private readonly IActivityLogService _activityLogService;
    private readonly ICurrentUserService _currentUser;
    private readonly IWebHostEnvironment _environment;

    public AdminController(
        IDashboardService dashboardService,
        IManagementService managementService,
        IActivityLogService activityLogService,
        ICurrentUserService currentUser,
        IWebHostEnvironment environment)
    {
        _dashboardService = dashboardService;
        _managementService = managementService;
        _activityLogService = activityLogService;
        _currentUser = currentUser;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(await _dashboardService.GetAdminDashboardAsync());
    }

    [HttpGet]
    public async Task<IActionResult> EditUser(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var model = await _managementService.GetUserEditAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUser(UserEditViewModel model)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _managementService.UpdateUserAsync(model);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Updated user", model.Email);
        TempData["Toast"] = "User updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUser(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _managementService.ToggleUserSuspensionAsync(id);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Toggled suspension", $"User #{id}");
        TempData["Toast"] = "User status updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _managementService.DeleteUserAsync(id);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Deleted user", $"User #{id}");
        TempData["Toast"] = "User deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditField(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var model = await _managementService.GetFieldEditAsync(id);
        return model is null ? NotFound() : View("~/Views/Owner/EditField.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditField(FieldUpsertViewModel model)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View("~/Views/Owner/EditField.cshtml", model);
        }

        if (model.ClosingHour <= model.OpeningHour)
        {
            ModelState.AddModelError(nameof(model.ClosingHour), "Closing hour must be after opening hour.");
            return View("~/Views/Owner/EditField.cshtml", model);
        }

        await _managementService.UpsertFieldAsync(model, null, _environment.WebRootPath);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Updated field", model.Name);
        TempData["Toast"] = "Field updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteField(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _managementService.DeleteFieldAsync(id);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Deleted field", $"Field #{id}");
        TempData["Toast"] = "Field deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteTeam(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _managementService.DeleteTeamAsync(id);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Deleted team", $"Team #{id}");
        TempData["Toast"] = "Team deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BookingStatus(int id, string status)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _managementService.UpdateBookingStatusAsync(id, status);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Updated booking", $"Booking #{id} => {status}");
        TempData["Toast"] = "Booking status updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var order = await _managementService.GetOrderAsync(id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OrderStatus(int id, string status, string paymentStatus)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _managementService.UpdateOrderStatusAsync(id, status, paymentStatus);
        await _activityLogService.LogAsync(_currentUser.UserId, "Admin", "Updated store order", $"Order #{id} => {status}");
        TempData["Toast"] = "Order status updated.";
        return RedirectToAction(nameof(OrderDetails), new { id });
    }

    private bool IsAdmin()
    {
        return _currentUser.IsInRole(UserRoles.Admin);
    }
}
