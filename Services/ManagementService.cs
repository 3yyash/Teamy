using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;
using MVC.ViewModels;

namespace MVC.Services;

public interface IManagementService
{
    Task<UserEditViewModel?> GetUserEditAsync(int id);
    Task UpdateUserAsync(UserEditViewModel model);
    Task DeleteUserAsync(int id);
    Task ToggleUserSuspensionAsync(int id);
    Task<FieldUpsertViewModel?> GetFieldEditAsync(int id);
    Task<bool> FieldBelongsToOwnerAsync(int fieldId, int ownerId);
    Task<bool> BookingBelongsToOwnerAsync(int bookingId, int ownerId);
    Task<Field> UpsertFieldAsync(FieldUpsertViewModel model, int? ownerId, string webRootPath);
    Task DeleteFieldAsync(int id);
    Task UpdateBookingStatusAsync(int id, string status);
}

public class ManagementService : IManagementService
{
    private readonly TeamyDbContext _context;

    public ManagementService(TeamyDbContext context)
    {
        _context = context;
    }

    public async Task<UserEditViewModel?> GetUserEditAsync(int id)
    {
        return await _context.Users
            .Where(u => u.Id == id)
            .Select(u => new UserEditViewModel
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role,
                IsSuspended = u.IsSuspended
            })
            .FirstOrDefaultAsync();
    }

    public async Task UpdateUserAsync(UserEditViewModel model)
    {
        var user = await _context.Users.FindAsync(model.Id) ?? throw new InvalidOperationException("User not found.");
        user.Name = model.Name;
        user.Email = model.Email;
        user.Phone = model.Phone;
        user.Role = model.Role;
        user.IsSuspended = model.IsSuspended;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
        {
            return;
        }

        var bookings = await _context.Bookings.Include(b => b.Payment).Where(b => b.UserId == id).ToListAsync();
        _context.Payments.RemoveRange(bookings.Where(b => b.Payment is not null).Select(b => b.Payment!));
        _context.Bookings.RemoveRange(bookings);
        _context.TeamMembers.RemoveRange(_context.TeamMembers.Where(m => m.UserId == id));
        _context.Coaches.RemoveRange(_context.Coaches.Where(c => c.UserId == id));

        var ownedFields = await _context.Fields.Where(f => f.OwnerId == id).ToListAsync();
        foreach (var field in ownedFields)
        {
            field.OwnerId = null;
        }

        var ownedTeams = await _context.Teams.Include(t => t.Members).Where(t => t.OwnerId == id).ToListAsync();
        _context.TeamMembers.RemoveRange(ownedTeams.SelectMany(t => t.Members));
        _context.Teams.RemoveRange(ownedTeams);

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task ToggleUserSuspensionAsync(int id)
    {
        var user = await _context.Users.FindAsync(id) ?? throw new InvalidOperationException("User not found.");
        user.IsSuspended = !user.IsSuspended;
        await _context.SaveChangesAsync();
    }

    public async Task<FieldUpsertViewModel?> GetFieldEditAsync(int id)
    {
        return await _context.Fields
            .Where(f => f.Id == id)
            .Select(f => new FieldUpsertViewModel
            {
                Id = f.Id,
                Name = f.Name,
                Location = f.Location,
                PricePerHour = f.PricePerHour,
                ImageUrl = f.ImageUrl,
                PricingTier = f.PricingTier,
                TurfType = f.TurfType,
                MatchType = f.MatchType,
                Facilities = f.Facilities,
                OpeningHour = f.OpeningHour,
                ClosingHour = f.ClosingHour,
                IsActive = f.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public Task<bool> FieldBelongsToOwnerAsync(int fieldId, int ownerId)
    {
        return _context.Fields.AnyAsync(f => f.Id == fieldId && f.OwnerId == ownerId);
    }

    public Task<bool> BookingBelongsToOwnerAsync(int bookingId, int ownerId)
    {
        return _context.Bookings.Include(b => b.Field).AnyAsync(b => b.Id == bookingId && b.Field.OwnerId == ownerId);
    }

    public async Task<Field> UpsertFieldAsync(FieldUpsertViewModel model, int? ownerId, string webRootPath)
    {
        var field = model.Id == 0
            ? new Field { OwnerId = ownerId }
            : await _context.Fields.FindAsync(model.Id) ?? throw new InvalidOperationException("Field not found.");

        field.Name = model.Name;
        field.Location = model.Location;
        field.PricePerHour = model.PricePerHour;
        field.PricingTier = model.PricingTier;
        field.TurfType = model.TurfType;
        field.MatchType = model.MatchType;
        field.Facilities = model.Facilities;
        field.OpeningHour = model.OpeningHour;
        field.ClosingHour = model.ClosingHour;
        field.IsActive = model.IsActive;
        field.ImageUrl = await ResolveImageUrlAsync(model, webRootPath);

        if (ownerId.HasValue)
        {
            field.OwnerId = ownerId;
        }

        if (model.Id == 0)
        {
            field.Rating = 4.5m;
            field.ReviewsCount = 0;
            _context.Fields.Add(field);
        }

        await _context.SaveChangesAsync();
        return field;
    }

    public async Task DeleteFieldAsync(int id)
    {
        var field = await _context.Fields.Include(f => f.Bookings).ThenInclude(b => b.Payment).FirstOrDefaultAsync(f => f.Id == id);
        if (field is null)
        {
            return;
        }

        _context.Payments.RemoveRange(field.Bookings.Where(b => b.Payment is not null).Select(b => b.Payment!));
        _context.Bookings.RemoveRange(field.Bookings);
        _context.Fields.Remove(field);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBookingStatusAsync(int id, string status)
    {
        var booking = await _context.Bookings.FindAsync(id) ?? throw new InvalidOperationException("Booking not found.");
        booking.Status = status;
        await _context.SaveChangesAsync();
    }

    private static async Task<string> ResolveImageUrlAsync(FieldUpsertViewModel model, string webRootPath)
    {
        if (model.ImageFile is null || model.ImageFile.Length == 0)
        {
            return string.IsNullOrWhiteSpace(model.ImageUrl) ? "/images/bg_1.jpg" : model.ImageUrl;
        }

        var uploads = Path.Combine(webRootPath, "uploads", "fields");
        Directory.CreateDirectory(uploads);
        var extension = Path.GetExtension(model.ImageFile.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploads, fileName);

        await using var stream = File.Create(filePath);
        await model.ImageFile.CopyToAsync(stream);

        return $"/uploads/fields/{fileName}";
    }
}
