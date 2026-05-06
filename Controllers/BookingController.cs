using Microsoft.AspNetCore.Mvc;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class BookingController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IFieldService _fieldService;
    private readonly ICurrentUserService _currentUser;

    public BookingController(IBookingService bookingService, IFieldService fieldService, ICurrentUserService currentUser)
    {
        _bookingService = bookingService;
        _fieldService = fieldService;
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
            Fields = await _fieldService.GetFieldsAsync()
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
            model.Fields = await _fieldService.GetFieldsAsync();
            return View(model);
        }

        var result = await _bookingService.CreateBookingAsync(_currentUser.UserId.Value, model.FieldId, model.DateTime);
        if (!result.Succeeded || result.Booking is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Booking could not be created.");
            model.Fields = await _fieldService.GetFieldsAsync();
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
}
