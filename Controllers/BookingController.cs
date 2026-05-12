using Microsoft.AspNetCore.Mvc;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class BookingController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IFieldService _fieldService;
    private readonly ITeamService _teamService;
    private readonly ICurrentUserService _currentUser;

    public BookingController(IBookingService bookingService, IFieldService fieldService, ITeamService teamService, ICurrentUserService currentUser)
    {
        _bookingService = bookingService;
        _fieldService = fieldService;
        _teamService = teamService;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index()
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(await _bookingService.GetUserBookingsAsync(_currentUser.UserId.Value));
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? fieldId)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(new CreateBookingViewModel
        {
            FieldId = fieldId ?? 0,
            Fields = await _fieldService.GetFieldsAsync(),
            Teams = _currentUser.UserId.HasValue ? await _teamService.GetUserTeamsAsync(_currentUser.UserId.Value) : []
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookingViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            await PopulateBookingLookupsAsync(model);
            return View(model);
        }

        var result = await _bookingService.CreateBookingAsync(_currentUser.UserId.Value, model.FieldId, model.DateTime, model.TeamId);
        if (!result.Succeeded || result.Booking is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Booking could not be created.");
            await PopulateBookingLookupsAsync(model);
            return View(model);
        }

        TempData["Toast"] = "Booking created. Complete payment to confirm your slot.";
        return RedirectToAction("Checkout", "Payment", new { bookingId = result.Booking.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Availability(int fieldId, DateTime dateTime)
    {
        return Json(new { available = await _bookingService.IsAvailableAsync(fieldId, dateTime) });
    }

    private async Task PopulateBookingLookupsAsync(CreateBookingViewModel model)
    {
        model.Fields = await _fieldService.GetFieldsAsync();
        model.Teams = _currentUser.UserId.HasValue ? await _teamService.GetUserTeamsAsync(_currentUser.UserId.Value) : [];
    }
}
