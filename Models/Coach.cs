namespace MVC.Models;

public class Coach
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int Experience { get; set; }
    public decimal Price { get; set; }
}
