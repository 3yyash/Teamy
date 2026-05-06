using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IFieldService _fieldService;
    private readonly ITeamService _teamService;
    private readonly ICoachService _coachService;
    private readonly IBookingService _bookingService;

    public HomeController(
        ILogger<HomeController> logger,
        IFieldService fieldService,
        ITeamService teamService,
        ICoachService coachService,
        IBookingService bookingService)
    {
        _logger = logger;
        _fieldService = fieldService;
        _teamService = teamService;
        _coachService = coachService;
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel
        {
            FeaturedFields = (await _fieldService.GetFieldsAsync()).Take(3).ToList(),
            Teams = (await _teamService.GetTeamsAsync()).Take(3).ToList(),
            Coaches = (await _coachService.GetCoachesAsync()).Take(3).ToList(),
            UpcomingBookings = await _bookingService.GetUpcomingBookingsAsync(5),
            FieldCount = await _fieldService.CountAsync(),
            TeamCount = await _teamService.CountAsync(),
            CoachCount = await _coachService.CountAsync(),
            BookingCount = await _bookingService.CountAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Matches()
    {
        return View(await _fieldService.GetFieldsAsync());
    }

    public async Task<IActionResult> Players()
    {
        return View(await _coachService.GetCoachesAsync());
    }

    public IActionResult Blog()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
