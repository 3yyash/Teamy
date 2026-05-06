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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();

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

    }
}
