using Microsoft.EntityFrameworkCore;
using MVC.Models;
using MVC.Services;

namespace MVC.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<TeamyDbContext>();
        var passwordService = services.GetRequiredService<IPasswordService>();
        var configuration = services.GetRequiredService<IConfiguration>();

        await SeedRolesAsync(context);
        await SeedAdminAsync(context, passwordService, configuration);
        await SeedDemoDataAsync(context, passwordService);
        await EnrichDemoDataAsync(context);
        await SeedStoreAsync(context);
    }

    private static async Task SeedRolesAsync(TeamyDbContext context)
    {
        foreach (var role in UserRoles.All)
        {
            if (!await context.AppRoles.AnyAsync(r => r.Name == role))
            {
                context.AppRoles.Add(new AppRole { Name = role });
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminAsync(TeamyDbContext context, IPasswordService passwordService, IConfiguration configuration)
    {
        var email = configuration["SeedAdmin:Email"] ?? "admin@teamy.com";
        if (await context.Users.AnyAsync(u => u.Email == email))
        {
            return;
        }

        context.Users.Add(new User
        {
            Name = configuration["SeedAdmin:Name"] ?? "Teamy Admin",
            Email = email,
            Phone = configuration["SeedAdmin:Phone"] ?? "01000000001",
            Password = passwordService.Hash(configuration["SeedAdmin:Password"] ?? "Admin@123"),
            Role = UserRoles.Admin
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedDemoDataAsync(TeamyDbContext context, IPasswordService passwordService)
    {
        if (await context.Fields.AnyAsync(f => f.Name == "Teamy Arena"))
        {
            return;
        }

        var users = new[]
        {
            new User { Name = "Ahmed Hassan Mahmoud", Email = "ahmed.hassan@teamy.com", Phone = "01023456789", Role = UserRoles.Player },
            new User { Name = "Omar Khaled Mostafa", Email = "omar.khaled@teamy.com", Phone = "01114567890", Role = UserRoles.Player },
            new User { Name = "Youssef Tarek Ali", Email = "youssef.tarek@teamy.com", Phone = "01225678901", Role = UserRoles.Player },
            new User { Name = "Karim Samir Fouad", Email = "karim.samir@teamy.com", Phone = "01556789012", Role = UserRoles.Player },
            new User { Name = "Mahmoud Adel Ibrahim", Email = "mahmoud.adel@teamy.com", Phone = "01067890123", Role = UserRoles.Owner },
            new User { Name = "Mostafa Nabil Saleh", Email = "mostafa.nabil@teamy.com", Phone = "01178901234", Role = UserRoles.Owner },
            new User { Name = "Hossam El Din Farouk", Email = "hossam.farouk@teamy.com", Phone = "01289012345", Role = UserRoles.Coach },
            new User { Name = "Mohamed Ashraf Zaki", Email = "mohamed.ashraf@teamy.com", Phone = "01590123456", Role = UserRoles.Coach }
        };

        foreach (var user in users)
        {
            user.Password = passwordService.Hash("User@123");
            context.Users.Add(user);
        }

        await context.SaveChangesAsync();

        var owner1 = users.Single(u => u.Email == "mahmoud.adel@teamy.com");
        var owner2 = users.Single(u => u.Email == "mostafa.nabil@teamy.com");
        var coach1 = users.Single(u => u.Email == "hossam.farouk@teamy.com");
        var coach2 = users.Single(u => u.Email == "mohamed.ashraf@teamy.com");

        context.Coaches.AddRange(
            new Coach { UserId = coach1.Id, Experience = 9, Price = 450 },
            new Coach { UserId = coach2.Id, Experience = 6, Price = 350 });

        var fields = new[]
        {
            new Field { Name = "Teamy Arena", Location = "Nasr City, Cairo", PricePerHour = 650, OwnerId = owner1.Id, PricingTier = "Pro", TurfType = "FIFA-grade artificial turf", MatchType = "5-a-side", Rating = 4.8m, ReviewsCount = 128, Facilities = "Changing rooms, floodlights, parking, showers", ImageUrl = "/images/bg_1.jpg" },
            new Field { Name = "El Shooters Club", Location = "Maadi, Cairo", PricePerHour = 700, OwnerId = owner1.Id, PricingTier = "Premium", TurfType = "Hybrid turf", MatchType = "7-a-side", Rating = 4.7m, ReviewsCount = 96, Facilities = "Cafe, lockers, floodlights, referee", ImageUrl = "/images/bg_2.jpg" },
            new Field { Name = "Future Stadium", Location = "New Cairo, Cairo", PricePerHour = 850, OwnerId = owner2.Id, PricingTier = "Elite", TurfType = "Natural grass", MatchType = "11-a-side", Rating = 4.9m, ReviewsCount = 174, Facilities = "Grandstand, medical room, pro lighting, parking", ImageUrl = "/images/bg_3.jpg" },
            new Field { Name = "Eagles Court", Location = "Sporting, Alexandria", PricePerHour = 600, OwnerId = owner2.Id, PricingTier = "Pro", TurfType = "Artificial turf", MatchType = "6-a-side", Rating = 4.6m, ReviewsCount = 81, Facilities = "Sea breeze seating, lockers, floodlights", ImageUrl = "/images/img_1.jpg" },
            new Field { Name = "Arena Five", Location = "Mansoura", PricePerHour = 500, OwnerId = owner1.Id, PricingTier = "Standard", TurfType = "Artificial turf", MatchType = "5-a-side", Rating = 4.5m, ReviewsCount = 62, Facilities = "Changing rooms, ball rental, parking", ImageUrl = "/images/img_2.jpg" },
            new Field { Name = "Delta Kickoff Park", Location = "Tanta", PricePerHour = 450, OwnerId = owner2.Id, PricingTier = "Value", TurfType = "Artificial turf", MatchType = "5-a-side", Rating = 4.4m, ReviewsCount = 54, Facilities = "Floodlights, cafe, prayer room", ImageUrl = "/images/img_3.jpg" },
            new Field { Name = "Zagazig Champions Pitch", Location = "Zagazig", PricePerHour = 420, OwnerId = owner1.Id, PricingTier = "Value", TurfType = "Short-pile turf", MatchType = "5-a-side", Rating = 4.3m, ReviewsCount = 47, Facilities = "Floodlights, parking, water station", ImageUrl = "/images/SOCCER.png" }
        };
        context.Fields.AddRange(fields);

        var cairoRovers = new Team { Name = "Cairo Rovers", OwnerId = owner1.Id, SkillLevel = "Advanced", Rating = 4.8m, Wins = 18, Draws = 4, Losses = 3, RecentActivity = "Won 3 of their last 4 matches in Nasr City." };
        var alexUnited = new Team { Name = "Alex United", OwnerId = owner2.Id, SkillLevel = "Intermediate", Rating = 4.6m, Wins = 12, Draws = 6, Losses = 5, RecentActivity = "Hosting Friday evening friendlies in Alexandria." };
        var deltaStars = new Team { Name = "Delta Stars", OwnerId = owner1.Id, SkillLevel = "Casual", Rating = 4.4m, Wins = 9, Draws = 5, Losses = 7, RecentActivity = "Recruiting two defenders for weekly Delta matches." };
        context.Teams.AddRange(cairoRovers, alexUnited, deltaStars);
        await context.SaveChangesAsync();

        context.TeamMembers.AddRange(
            new TeamMember { TeamId = cairoRovers.Id, UserId = owner1.Id },
            new TeamMember { TeamId = cairoRovers.Id, UserId = users[0].Id },
            new TeamMember { TeamId = cairoRovers.Id, UserId = users[1].Id },
            new TeamMember { TeamId = alexUnited.Id, UserId = owner2.Id },
            new TeamMember { TeamId = alexUnited.Id, UserId = users[2].Id },
            new TeamMember { TeamId = deltaStars.Id, UserId = owner1.Id },
            new TeamMember { TeamId = deltaStars.Id, UserId = users[3].Id });

        var today = DateTime.Today;
        context.Bookings.AddRange(
            new Booking { UserId = users[0].Id, FieldId = fields[0].Id, DateTime = today.AddDays(1).AddHours(18), Status = BookingStatuses.Confirmed },
            new Booking { UserId = users[1].Id, FieldId = fields[1].Id, DateTime = today.AddDays(2).AddHours(20), Status = BookingStatuses.PendingPayment },
            new Booking { UserId = users[2].Id, FieldId = fields[2].Id, DateTime = today.AddDays(3).AddHours(19), Status = BookingStatuses.Confirmed },
            new Booking { UserId = users[3].Id, FieldId = fields[3].Id, DateTime = today.AddDays(4).AddHours(21), Status = BookingStatuses.PendingPayment },
            new Booking { UserId = users[0].Id, FieldId = fields[4].Id, DateTime = today.AddDays(-2).AddHours(18), Status = BookingStatuses.Confirmed });

        await context.SaveChangesAsync();

        var paidBookings = await context.Bookings
            .Include(b => b.Field)
            .Where(b => b.Status == BookingStatuses.Confirmed)
            .ToListAsync();

        context.Payments.AddRange(paidBookings.Select(booking => new Payment
        {
            BookingId = booking.Id,
            Amount = booking.Field.PricePerHour,
            Status = PaymentStatuses.Paid
        }));

        await context.SaveChangesAsync();
    }

    private static async Task EnrichDemoDataAsync(TeamyDbContext context)
    {
        var fieldProfiles = new Dictionary<string, (string Image, string Tier, string Turf, string Type, decimal Rating, int Reviews, string Facilities)>
        {
            ["Teamy Arena"] = ("/images/bg_1.jpg", "Pro", "FIFA-grade artificial turf", "5-a-side", 4.8m, 128, "Changing rooms, floodlights, parking, showers"),
            ["El Shooters Club"] = ("/images/bg_2.jpg", "Premium", "Hybrid turf", "7-a-side", 4.7m, 96, "Cafe, lockers, floodlights, referee"),
            ["Future Stadium"] = ("/images/bg_3.jpg", "Elite", "Natural grass", "11-a-side", 4.9m, 174, "Grandstand, medical room, pro lighting, parking"),
            ["Eagles Court"] = ("/images/img_1.jpg", "Pro", "Artificial turf", "6-a-side", 4.6m, 81, "Sea breeze seating, lockers, floodlights"),
            ["Arena Five"] = ("/images/img_2.jpg", "Standard", "Artificial turf", "5-a-side", 4.5m, 62, "Changing rooms, ball rental, parking"),
            ["Delta Kickoff Park"] = ("/images/img_3.jpg", "Value", "Artificial turf", "5-a-side", 4.4m, 54, "Floodlights, cafe, prayer room"),
            ["Zagazig Champions Pitch"] = ("/images/SOCCER.png", "Value", "Short-pile turf", "5-a-side", 4.3m, 47, "Floodlights, parking, water station")
        };

        var fields = await context.Fields.ToListAsync();
        foreach (var field in fields)
        {
            if (!fieldProfiles.TryGetValue(field.Name, out var profile))
            {
                continue;
            }

            field.ImageUrl = profile.Image;
            field.PricingTier = profile.Tier;
            field.TurfType = profile.Turf;
            field.MatchType = profile.Type;
            field.Rating = profile.Rating;
            field.ReviewsCount = profile.Reviews;
            field.Facilities = profile.Facilities;
            field.OpeningHour = field.PricingTier == "Elite" ? 14 : 16;
            field.ClosingHour = 24;
            field.IsActive = true;
        }

        var teamProfiles = new Dictionary<string, (string Level, decimal Rating, int Wins, int Draws, int Losses, string Activity, string City, int MaxPlayers, string Description)>
        {
            ["Cairo Rovers"] = ("Advanced", 4.8m, 18, 4, 3, "Won 3 of their last 4 matches in Nasr City.", "Cairo", 14, "High-tempo Cairo squad focused on weekly competitive football."),
            ["Alex United"] = ("Intermediate", 4.6m, 12, 6, 5, "Hosting Friday evening friendlies in Alexandria.", "Alexandria", 12, "Friendly coastal team with organized Friday match nights."),
            ["Delta Stars"] = ("Casual", 4.4m, 9, 5, 7, "Recruiting two defenders for weekly Delta matches.", "Tanta", 16, "Community-first Delta squad open to new players.")
        };

        var teams = await context.Teams.ToListAsync();
        foreach (var team in teams)
        {
            if (!teamProfiles.TryGetValue(team.Name, out var profile))
            {
                continue;
            }

            team.SkillLevel = profile.Level;
            team.Rating = profile.Rating;
            team.Wins = profile.Wins;
            team.Draws = profile.Draws;
            team.Losses = profile.Losses;
            team.RecentActivity = profile.Activity;
            team.City = profile.City;
            team.MaxPlayers = profile.MaxPlayers;
            team.Description = profile.Description;
            team.SportType = "Football";
            team.LogoUrl = "/images/logo_1.png";
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedStoreAsync(TeamyDbContext context)
    {
        if (await context.ProductCategories.AnyAsync())
        {
            return;
        }

        var categories = new[]
        {
            new ProductCategory { Name = "Footballs" },
            new ProductCategory { Name = "Jerseys" },
            new ProductCategory { Name = "Gloves" },
            new ProductCategory { Name = "Shoes" },
            new ProductCategory { Name = "Training" },
            new ProductCategory { Name = "Accessories" }
        };
        context.ProductCategories.AddRange(categories);
        await context.SaveChangesAsync();

        context.Products.AddRange(
            new Product { Name = "Adidas UCL League Ball", ProductCategoryId = categories[0].Id, Price = 1450, StockQuantity = 24, Rating = 4.8m, ImageUrl = "https://images.unsplash.com/photo-1614632537197-38a17061c2bd?auto=format&fit=crop&w=900&q=80", Description = "Match-quality football for weekly competitive games." },
            new Product { Name = "Egypt Home Jersey", ProductCategoryId = categories[1].Id, Price = 1200, StockQuantity = 40, Rating = 4.7m, ImageUrl = "https://images.unsplash.com/photo-1523398002811-999ca8dec234?auto=format&fit=crop&w=900&q=80", Description = "Breathable red football jersey inspired by Egypt match nights." },
            new Product { Name = "Pro Keeper Gloves", ProductCategoryId = categories[2].Id, Price = 950, StockQuantity = 18, Rating = 4.6m, ImageUrl = "https://images.unsplash.com/photo-1579952363873-27f3bade9f55?auto=format&fit=crop&w=900&q=80", Description = "Grip-focused goalkeeper gloves for turf and grass." },
            new Product { Name = "Speed Turf Shoes", ProductCategoryId = categories[3].Id, Price = 2300, StockQuantity = 16, Rating = 4.8m, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=900&q=80", Description = "Lightweight football shoes for artificial turf." },
            new Product { Name = "Agility Cone Set", ProductCategoryId = categories[4].Id, Price = 420, StockQuantity = 60, Rating = 4.5m, ImageUrl = "https://images.unsplash.com/photo-1518611012118-696072aa579a?auto=format&fit=crop&w=900&q=80", Description = "Training cones for speed, passing, and footwork drills." },
            new Product { Name = "Team Captain Armband", ProductCategoryId = categories[5].Id, Price = 180, StockQuantity = 100, Rating = 4.4m, ImageUrl = "https://images.unsplash.com/photo-1574629810360-7efbbe195018?auto=format&fit=crop&w=900&q=80", Description = "Adjustable armband for captains and team leaders." });

        await context.SaveChangesAsync();
    }
}
