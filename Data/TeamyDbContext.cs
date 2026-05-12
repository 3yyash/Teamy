using Microsoft.EntityFrameworkCore;
using MVC.Models;

namespace MVC.Data;

public class TeamyDbContext : DbContext
{
    public TeamyDbContext(DbContextOptions<TeamyDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<AppRole> AppRoles => Set<AppRole>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Field> Fields => Set<Field>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Coach> Coaches => Set<Coach>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<TeamInvite> TeamInvites => Set<TeamInvite>();
    public DbSet<FieldImage> FieldImages => Set<FieldImage>();
    public DbSet<FieldAvailability> FieldAvailabilities => Set<FieldAvailability>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(user => user.Rating)
            .HasPrecision(3, 2);

        modelBuilder.Entity<AppRole>()
            .HasIndex(role => role.Name)
            .IsUnique();

        modelBuilder.Entity<Field>()
            .Property(field => field.PricePerHour)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Field>()
            .Property(field => field.Rating)
            .HasPrecision(3, 2);

        modelBuilder.Entity<Team>()
            .Property(team => team.Rating)
            .HasPrecision(3, 2);

        modelBuilder.Entity<Coach>()
            .Property(coach => coach.Price)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Payment>()
            .Property(payment => payment.Amount)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Team>()
            .HasOne(team => team.Owner)
            .WithMany(user => user.OwnedTeams)
            .HasForeignKey(team => team.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TeamMember>()
            .HasKey(member => new { member.TeamId, member.UserId });

        modelBuilder.Entity<TeamMember>()
            .HasOne(member => member.Team)
            .WithMany(team => team.Members)
            .HasForeignKey(member => member.TeamId);

        modelBuilder.Entity<TeamMember>()
            .HasOne(member => member.User)
            .WithMany(user => user.TeamMemberships)
            .HasForeignKey(member => member.UserId);

        modelBuilder.Entity<Booking>()
            .HasOne(booking => booking.User)
            .WithMany(user => user.Bookings)
            .HasForeignKey(booking => booking.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(booking => booking.Field)
            .WithMany(field => field.Bookings)
            .HasForeignKey(booking => booking.FieldId);

        modelBuilder.Entity<Booking>()
            .HasOne(booking => booking.Team)
            .WithMany(team => team.Bookings)
            .HasForeignKey(booking => booking.TeamId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Field>()
            .HasOne(field => field.Owner)
            .WithMany()
            .HasForeignKey(field => field.OwnerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Coach>()
            .HasKey(coach => coach.UserId);

        modelBuilder.Entity<Coach>()
            .HasOne(coach => coach.User)
            .WithOne(user => user.CoachProfile)
            .HasForeignKey<Coach>(coach => coach.UserId);

        modelBuilder.Entity<Payment>()
            .HasOne(payment => payment.Booking)
            .WithOne(booking => booking.Payment)
            .HasForeignKey<Payment>(payment => payment.BookingId);

        modelBuilder.Entity<ActivityLog>()
            .HasOne(log => log.User)
            .WithMany()
            .HasForeignKey(log => log.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<TeamInvite>()
            .HasOne(invite => invite.Team)
            .WithMany(team => team.Invites)
            .HasForeignKey(invite => invite.TeamId);

        modelBuilder.Entity<TeamInvite>()
            .HasOne(invite => invite.InvitedByUser)
            .WithMany()
            .HasForeignKey(invite => invite.InvitedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FieldImage>()
            .HasOne(image => image.Field)
            .WithMany()
            .HasForeignKey(image => image.FieldId);

        modelBuilder.Entity<FieldAvailability>()
            .HasOne(slot => slot.Field)
            .WithMany()
            .HasForeignKey(slot => slot.FieldId);

        modelBuilder.Entity<Product>()
            .Property(product => product.Price)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Product>()
            .Property(product => product.Rating)
            .HasPrecision(3, 2);

        modelBuilder.Entity<Product>()
            .HasOne(product => product.ProductCategory)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.ProductCategoryId);

        modelBuilder.Entity<ProductReview>()
            .HasOne(review => review.Product)
            .WithMany(product => product.Reviews)
            .HasForeignKey(review => review.ProductId);

        modelBuilder.Entity<ProductReview>()
            .HasOne(review => review.User)
            .WithMany()
            .HasForeignKey(review => review.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .Property(order => order.TotalAmount)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Order>()
            .HasOne(order => order.User)
            .WithMany()
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .Property(item => item.UnitPrice)
            .HasPrecision(10, 2);

        modelBuilder.Entity<OrderItem>()
            .HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
