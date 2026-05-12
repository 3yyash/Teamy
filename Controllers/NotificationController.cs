using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;
using MVC.Services;

namespace MVC.Controllers;

public class NotificationController : Controller
{
    private readonly TeamyDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public NotificationController(TeamyDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index()
    {
        if (!_currentUser.IsAuthenticated)
        {
            return RedirectToAction("Login", "Auth");
        }

        var logs = await _context.ActivityLogs
            .Include(log => log.User)
            .Where(log => log.UserId == _currentUser.UserId || log.UserId == null || _currentUser.Role == UserRoles.Admin)
            .OrderByDescending(log => log.CreatedAt)
            .Take(40)
            .ToListAsync();

        return View(logs);
    }
}
