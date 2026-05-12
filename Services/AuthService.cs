using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface IAuthService
{
    Task<User?> LoginAsync(string email, string password);
    Task<(bool Succeeded, string? Error, User? User)> RegisterAsync(string name, string email, string password, string role, string phone = "");
    Task<User> GetOrCreateGoogleUserAsync(string email, string name, string googleSubject, string profileImageUrl);
}

public class AuthService : IAuthService
{
    private readonly TeamyDbContext _context;
    private readonly IPasswordService _passwordService;

    public AuthService(TeamyDbContext context, IPasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        return user is not null && !user.IsSuspended && _passwordService.Verify(password, user.Password) ? user : null;
    }

    public async Task<(bool Succeeded, string? Error, User? User)> RegisterAsync(string name, string email, string password, string role, string phone = "")
    {
        if (!UserRoles.All.Contains(role))
        {
            return (false, "Invalid role selected.", null);
        }

        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            return (false, "Email is already registered.", null);
        }

        var user = new User
        {
            Name = name,
            Email = email,
            Phone = phone,
            Password = _passwordService.Hash(password),
            Role = role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        if (role == UserRoles.Coach)
        {
            _context.Coaches.Add(new Coach { UserId = user.Id, Experience = 1, Price = 250 });
            await _context.SaveChangesAsync();
        }

        return (true, null, user);
    }

    public async Task<User> GetOrCreateGoogleUserAsync(string email, string name, string googleSubject, string profileImageUrl)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email || u.GoogleSubject == googleSubject);
        if (user is null)
        {
            user = new User
            {
                Name = string.IsNullOrWhiteSpace(name) ? email.Split('@')[0] : name,
                Email = email,
                Password = _passwordService.Hash(Guid.NewGuid().ToString("N")),
                Role = UserRoles.Player,
                GoogleSubject = googleSubject,
                ProfileImageUrl = profileImageUrl,
                Position = "Player",
                Rating = 4.5m
            };
            _context.Users.Add(user);
        }
        else
        {
            user.GoogleSubject = googleSubject;
            if (!string.IsNullOrWhiteSpace(profileImageUrl))
            {
                user.ProfileImageUrl = profileImageUrl;
            }
        }

        await _context.SaveChangesAsync();
        return user;
    }
}
