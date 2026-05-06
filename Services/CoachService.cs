using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface ICoachService
{
    Task<List<Coach>> GetCoachesAsync();
    Task<int> CountAsync();
}

public class CoachService : ICoachService
{
    private readonly TeamyDbContext _context;

    public CoachService(TeamyDbContext context)
    {
        _context = context;
    }

    public Task<List<Coach>> GetCoachesAsync()
    {
        return _context.Coaches
            .Include(coach => coach.User)
            .OrderBy(coach => coach.User.Name)
            .ToListAsync();
    }

    public Task<int> CountAsync()
    {
        return _context.Coaches.CountAsync();
    }
}
