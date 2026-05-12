using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class TeamController : Controller
{
    private readonly ITeamService _teamService;
    private readonly ICurrentUserService _currentUser;
    private readonly IActivityLogService _activityLogService;
    private readonly IWebHostEnvironment _environment;

    public TeamController(ITeamService teamService, ICurrentUserService currentUser, IActivityLogService activityLogService, IWebHostEnvironment environment)
    {
        _teamService = teamService;
        _currentUser = currentUser;
        _activityLogService = activityLogService;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _teamService.GetTeamsAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var team = await _teamService.GetTeamAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        var userId = _currentUser.UserId;
        return View(new TeamDetailsViewModel
        {
            Team = team,
            IsCaptain = userId == team.OwnerId,
            IsMember = userId.HasValue && team.Members.Any(member => member.UserId == userId.Value),
            BookingHistory = team.Bookings.OrderByDescending(booking => booking.DateTime).ToList(),
            Invite = new TeamInviteViewModel { TeamId = team.Id }
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!_currentUser.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        return View(new CreateTeamViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTeamViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var logoUrl = await ResolveLogoUrlAsync(model);
        var team = await _teamService.CreateTeamAsync(
            model.Name,
            _currentUser.UserId.Value,
            logoUrl,
            model.Description,
            model.MaxPlayers,
            model.City,
            model.SkillLevel,
            model.SportType);
        await _activityLogService.LogAsync(_currentUser.UserId, "Teams", "Created team", model.Name);
        TempData["Toast"] = "Team created successfully.";
        return RedirectToAction(nameof(Details), new { id = team.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var team = await _teamService.GetTeamAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        if (team.OwnerId != _currentUser.UserId && !_currentUser.IsInRole(UserRoles.Admin))
        {
            TempData["Toast"] = "Only the team captain can edit this team.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(new CreateTeamViewModel
        {
            Name = team.Name,
            LogoUrl = team.LogoUrl,
            Description = team.Description,
            MaxPlayers = team.MaxPlayers,
            City = team.City,
            SkillLevel = team.SkillLevel,
            SportType = team.SportType
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CreateTeamViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var logoUrl = await ResolveLogoUrlAsync(model);
        var editUserId = _currentUser.IsInRole(UserRoles.Admin) ? 0 : _currentUser.UserId.Value;
        await _teamService.UpdateTeamAsync(id, editUserId, model.Name, logoUrl, model.Description, model.MaxPlayers, model.City, model.SkillLevel, model.SportType);
        await _activityLogService.LogAsync(_currentUser.UserId, "Teams", "Updated team", model.Name);
        TempData["Toast"] = "Team updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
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
        if (joined)
        {
            await _activityLogService.LogAsync(_currentUser.UserId, "Teams", "Joined team", $"Team #{id}");
        }
        TempData["Toast"] = joined ? "You joined the team." : "You are already in this team.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave(int id)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var left = await _teamService.LeaveTeamAsync(id, _currentUser.UserId.Value);
        TempData["Toast"] = left ? "You left the team." : "Captain cannot leave their own team.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Invite(TeamInviteViewModel model)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return RedirectToAction("Login", "Auth");
        }

        if (!ModelState.IsValid)
        {
            TempData["Toast"] = "Enter a valid email invitation.";
            return RedirectToAction(nameof(Details), new { id = model.TeamId });
        }

        await _teamService.InviteMemberAsync(model.TeamId, _currentUser.UserId.Value, model.Email);
        await _activityLogService.LogAsync(_currentUser.UserId, "Teams", "Invited member", model.Email);
        TempData["Toast"] = "Invitation saved. Existing users are added automatically.";
        return RedirectToAction(nameof(Details), new { id = model.TeamId });
    }

    private async Task<string> ResolveLogoUrlAsync(CreateTeamViewModel model)
    {
        if (model.LogoFile is null || model.LogoFile.Length == 0)
        {
            return string.IsNullOrWhiteSpace(model.LogoUrl) ? "/images/logo.png" : model.LogoUrl;
        }

        var uploads = Path.Combine(_environment.WebRootPath, "uploads", "teams");
        Directory.CreateDirectory(uploads);
        var extension = Path.GetExtension(model.LogoFile.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploads, fileName);

        await using var stream = System.IO.File.Create(filePath);
        await model.LogoFile.CopyToAsync(stream);

        return $"/uploads/teams/{fileName}";
    }
}
