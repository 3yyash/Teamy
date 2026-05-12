using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Data;

namespace MVC.Controllers;

public class ProfileController : Controller
{
    private readonly TeamyDbContext _context;

    public ProfileController(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _context.Users
            .Include(u => u.Bookings)
            .ThenInclude(b => b.Field)
            .Include(u => u.TeamMemberships)
            .ThenInclude(m => m.Team)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user is null ? NotFound() : View(user);
    }
}
