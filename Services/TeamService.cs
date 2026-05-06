using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface ITeamService
{
    Task<List<Team>> GetTeamsAsync();
    Task<int> CountAsync();
    Task<Team> CreateTeamAsync(string name, int ownerId);
    Task<bool> JoinTeamAsync(int teamId, int userId);
}

public class TeamService : ITeamService
{
    private readonly TeamyDbContext _context;

    public TeamService(TeamyDbContext context)
    {
        _context = context;
    }

    public Task<List<Team>> GetTeamsAsync()
    {
        return _context.Teams
            .Include(team => team.Owner)
            .Include(team => team.Members)
            .ThenInclude(member => member.User)
            .OrderBy(team => team.Name)
            .ToListAsync();
    }

    public async Task<Team> CreateTeamAsync(string name, int ownerId)
    {
        var team = new Team { Name = name, OwnerId = ownerId };
        _context.Teams.Add(team);
        _context.TeamMembers.Add(new TeamMember { Team = team, UserId = ownerId });
        await _context.SaveChangesAsync();
        return team;
    }

    public Task<int> CountAsync()
    {
        return _context.Teams.CountAsync();
    }

    public async Task<bool> JoinTeamAsync(int teamId, int userId)
    {
        var exists = await _context.TeamMembers.AnyAsync(m => m.TeamId == teamId && m.UserId == userId);
        if (exists)
        {
            return false;
        }

        _context.TeamMembers.Add(new TeamMember { TeamId = teamId, UserId = userId });
        await _context.SaveChangesAsync();
        return true;
    }
}
