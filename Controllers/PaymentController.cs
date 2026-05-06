using Microsoft.AspNetCore.Mvc;
using MVC.Services;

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

        return booking is null ? NotFound() : View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(int bookingId)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var result = await _paymentService.PayAsync(bookingId, _currentUser.UserId.Value);
        if (!result.Succeeded)
        {
            TempData["PaymentError"] = result.Error;
        }
        else
        {
            TempData["Toast"] = "Payment completed. Your booking is confirmed.";
        }

        return RedirectToAction("Index", "Booking");
    }
}
