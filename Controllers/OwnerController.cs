using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class OwnerController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly IManagementService _managementService;
    private readonly IActivityLogService _activityLogService;
    private readonly ICurrentUserService _currentUser;
    private readonly IWebHostEnvironment _environment;

    public OwnerController(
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
        if (!IsOwner())
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(await _dashboardService.GetOwnerDashboardAsync(_currentUser.UserId!.Value));
    }

    [HttpGet]
    public IActionResult CreateField()
    {
        if (!IsOwner())
        {
            return RedirectToAction("Login", "Auth");
        }

        return View("EditField", new FieldUpsertViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> EditField(int id)
    {
        if (!IsOwner())
        {
            return RedirectToAction("Login", "Auth");
        }

        var model = await _managementService.GetFieldEditAsync(id);
        if (model is not null && !await _managementService.FieldBelongsToOwnerAsync(id, _currentUser.UserId!.Value))
        {
            return Forbid();
        }

        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveField(FieldUpsertViewModel model)
    {
        if (!IsOwner())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (model.Id != 0 && !await _managementService.FieldBelongsToOwnerAsync(model.Id, _currentUser.UserId!.Value))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View("EditField", model);
        }

        var field = await _managementService.UpsertFieldAsync(model, _currentUser.UserId, _environment.WebRootPath);
        await _activityLogService.LogAsync(_currentUser.UserId, "Owner", model.Id == 0 ? "Created field" : "Updated field", field.Name);
        TempData["Toast"] = "Field saved successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BookingStatus(int id, string status)
    {
        if (!IsOwner())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!await _managementService.BookingBelongsToOwnerAsync(id, _currentUser.UserId!.Value))
        {
            return Forbid();
        }

        await _managementService.UpdateBookingStatusAsync(id, status);
        await _activityLogService.LogAsync(_currentUser.UserId, "Owner", "Updated booking", $"Booking #{id} => {status}");
        TempData["Toast"] = "Booking request updated.";
        return RedirectToAction(nameof(Index));
    }

    private bool IsOwner()
    {
        return _currentUser.IsInRole(UserRoles.Owner, UserRoles.Admin) && _currentUser.UserId.HasValue;
    }
}
