using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface IActivityLogService
{
    Task LogAsync(int? userId, string area, string action, string details);
}

public class ActivityLogService : IActivityLogService
{
    private readonly TeamyDbContext _context;

    public ActivityLogService(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(int? userId, string area, string action, string details)
    {
        _context.ActivityLogs.Add(new ActivityLog
        {
            UserId = userId,
            Area = area,
            Action = action,
            Details = details,
            CreatedAt = DateTime.Now
        });

        await _context.SaveChangesAsync();
    }
}
