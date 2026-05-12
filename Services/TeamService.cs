using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface ITeamService
{
    Task<List<Team>> GetTeamsAsync();
    Task<Team?> GetTeamAsync(int id);
    Task<int> CountAsync();
    Task<Team> CreateTeamAsync(string name, int ownerId);
    Task<Team> CreateTeamAsync(string name, int ownerId, string logoUrl, string description, int maxPlayers, string city, string skillLevel, string sportType);
    Task UpdateTeamAsync(int teamId, int userId, string name, string logoUrl, string description, int maxPlayers, string city, string skillLevel, string sportType);
    Task<bool> LeaveTeamAsync(int teamId, int userId);
    Task InviteMemberAsync(int teamId, int invitedByUserId, string email);
    Task<List<Team>> GetUserTeamsAsync(int userId);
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
            .ThenInclude(user => user.Bookings)
            .OrderBy(team => team.Name)
            .ToListAsync();
    }

    public Task<Team?> GetTeamAsync(int id)
    {
        return _context.Teams
            .Include(team => team.Owner)
            .Include(team => team.Members)
            .ThenInclude(member => member.User)
            .ThenInclude(user => user.Bookings)
            .Include(team => team.Bookings)
            .ThenInclude(booking => booking.Field)
            .Include(team => team.Invites)
            .FirstOrDefaultAsync(team => team.Id == id);
    }

    public async Task<Team> CreateTeamAsync(string name, int ownerId)
    {
        return await CreateTeamAsync(name, ownerId, string.Empty, string.Empty, 12, "Cairo", "Intermediate", "Football");
    }

    public async Task<Team> CreateTeamAsync(string name, int ownerId, string logoUrl, string description, int maxPlayers, string city, string skillLevel, string sportType)
    {
        var team = new Team
        {
            Name = name,
            OwnerId = ownerId,
            LogoUrl = logoUrl,
            Description = description,
            MaxPlayers = maxPlayers,
            City = city,
            SkillLevel = skillLevel,
            SportType = sportType,
            RecentActivity = "New team created and ready to invite players.",
            Rating = 4.2m
        };
        _context.Teams.Add(team);
        _context.TeamMembers.Add(new TeamMember { Team = team, UserId = ownerId });
        await _context.SaveChangesAsync();
        return team;
    }

    public Task<int> CountAsync()
    {
        return _context.Teams.CountAsync();
    }

    public async Task UpdateTeamAsync(int teamId, int userId, string name, string logoUrl, string description, int maxPlayers, string city, string skillLevel, string sportType)
    {
        var team = await _context.Teams.FirstOrDefaultAsync(t => t.Id == teamId && (userId == 0 || t.OwnerId == userId))
            ?? throw new InvalidOperationException("Only the captain can edit this team.");

        team.Name = name;
        team.LogoUrl = logoUrl;
        team.Description = description;
        team.MaxPlayers = maxPlayers;
        team.City = city;
        team.SkillLevel = skillLevel;
        team.SportType = sportType;
        await _context.SaveChangesAsync();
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

    public async Task<bool> LeaveTeamAsync(int teamId, int userId)
    {
        var team = await _context.Teams.Include(t => t.Members).FirstOrDefaultAsync(t => t.Id == teamId);
        if (team is null || team.OwnerId == userId)
        {
            return false;
        }

        var membership = team.Members.FirstOrDefault(m => m.UserId == userId);
        if (membership is null)
        {
            return false;
        }

        _context.TeamMembers.Remove(membership);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task InviteMemberAsync(int teamId, int invitedByUserId, string email)
    {
        var team = await _context.Teams.FindAsync(teamId) ?? throw new InvalidOperationException("Team not found.");
        if (team.OwnerId != invitedByUserId)
        {
            throw new InvalidOperationException("Only the captain can invite members.");
        }

        var existingInvite = await _context.TeamInvites.AnyAsync(i => i.TeamId == teamId && i.Email == email && i.Status == "Pending");
        if (!existingInvite)
        {
            _context.TeamInvites.Add(new TeamInvite { TeamId = teamId, InvitedByUserId = invitedByUserId, Email = email });
        }

        var invitedUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (invitedUser is not null && !await _context.TeamMembers.AnyAsync(m => m.TeamId == teamId && m.UserId == invitedUser.Id))
        {
            _context.TeamMembers.Add(new TeamMember { TeamId = teamId, UserId = invitedUser.Id });
        }

        await _context.SaveChangesAsync();
    }

    public Task<List<Team>> GetUserTeamsAsync(int userId)
    {
        return _context.TeamMembers
            .Where(member => member.UserId == userId)
            .Select(member => member.Team)
            .OrderBy(team => team.Name)
            .ToListAsync();
    }
}
