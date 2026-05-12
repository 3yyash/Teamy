using Microsoft.AspNetCore.Mvc;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class PaymentController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly IPaymentService _paymentService;
    private readonly ICurrentUserService _currentUser;

    public PaymentController(IBookingService bookingService, IPaymentService paymentService, ICurrentUserService currentUser)
    {
        _bookingService = bookingService;
        _paymentService = paymentService;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Checkout(int bookingId)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var booking = await _bookingService.GetBookingAsync(bookingId);
        if (booking is not null && booking.UserId != _currentUser.UserId)
        {
            return Forbid();
        }

        return booking is null ? NotFound() : View(new PaymentCardViewModel { BookingId = booking.Id, Booking = booking });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(PaymentCardViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var booking = await _bookingService.GetBookingAsync(model.BookingId);
        if (booking is null || booking.UserId != _currentUser.UserId)
        {
            return NotFound();
        }

        model.Booking = booking;
        if (!ModelState.IsValid)
        {
            return View("Checkout", model);
        }

        var result = await _paymentService.PayAsync(model.BookingId, _currentUser.UserId.Value, model.CardNumber, model.CardholderName);
        if (!result.Succeeded)
        {
            TempData["PaymentError"] = result.Error;
            return View("Checkout", model);
        }
        else
        {
            TempData["Toast"] = $"Payment completed. Transaction {result.Payment?.TransactionReference} confirmed.";
        }

        return RedirectToAction("Index", "Booking");
    }
}
