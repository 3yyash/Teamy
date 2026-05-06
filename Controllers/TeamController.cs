using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class TeamController : Controller
{
    private readonly ITeamService _teamService;
    private readonly ICurrentUserService _currentUser;

    public TeamController(ITeamService teamService, ICurrentUserService currentUser)
    {
        _teamService = teamService;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _teamService.GetTeamsAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!_currentUser.IsInRole(UserRoles.Owner, UserRoles.Admin))
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(new CreateTeamViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTeamViewModel model)
    {
        if (!_currentUser.IsInRole(UserRoles.Owner, UserRoles.Admin) || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _teamService.CreateTeamAsync(model.Name, _currentUser.UserId.Value);
        TempData["Toast"] = "Team created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int id)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var joined = await _teamService.JoinTeamAsync(id, _currentUser.UserId.Value);
        TempData["Toast"] = joined ? "You joined the team." : "You are already in this team.";
        return RedirectToAction(nameof(Index));
    }
}
