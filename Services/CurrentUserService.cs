using MVC.Models;

namespace MVC.Services;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Name { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(params string[] roles);
}

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UserId => _httpContextAccessor.HttpContext?.Session.GetInt32("UserId");
    public string? Name => _httpContextAccessor.HttpContext?.Session.GetString("UserName");
    public string? Role => _httpContextAccessor.HttpContext?.Session.GetString("UserRole");
    public bool IsAuthenticated => UserId.HasValue;

    public bool IsInRole(params string[] roles)
    {
        return Role is not null && roles.Contains(Role);
    }
}
