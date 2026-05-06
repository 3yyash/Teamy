namespace MVC.Models;

public static class UserRoles
{
    public const string Player = "Player";
    public const string Coach = "Coach";
    public const string Owner = "Owner";
    public const string Admin = "Admin";

    public static readonly string[] All = [Player, Coach, Owner];
}
