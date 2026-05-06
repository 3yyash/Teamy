using Microsoft.AspNetCore.Mvc;
using MVC.Services;

namespace MVC.Controllers;

public class CoachController : Controller
{
    private readonly ICoachService _coachService;

    public CoachController(ICoachService coachService)
    {
        _coachService = coachService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _coachService.GetCoachesAsync());
    }
}
