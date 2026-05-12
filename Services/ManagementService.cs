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
    Task<bool> FieldImageBelongsToOwnerAsync(int imageId, int ownerId);
    Task<bool> BlockedSlotBelongsToOwnerAsync(int slotId, int ownerId);
    Task<bool> BookingBelongsToOwnerAsync(int bookingId, int ownerId);
    Task<Field> UpsertFieldAsync(FieldUpsertViewModel model, int? ownerId, string webRootPath);
    Task AddBlockedSlotAsync(int fieldId, DateTime date, int startHour, int endHour, string reason);
    Task DeleteBlockedSlotAsync(int id);
    Task DeleteFieldImageAsync(int id);
    Task DeleteFieldAsync(int id);
    Task UpdateBookingStatusAsync(int id, string status);
    Task DeleteTeamAsync(int id);
    Task<Order?> GetOrderAsync(int id);
    Task UpdateOrderStatusAsync(int id, string status, string paymentStatus);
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
        _context.ProductReviews.RemoveRange(_context.ProductReviews.Where(r => r.UserId == id));
        var orders = await _context.Orders.Include(o => o.Items).Where(o => o.UserId == id).ToListAsync();
        _context.OrderItems.RemoveRange(orders.SelectMany(o => o.Items));
        _context.Orders.RemoveRange(orders);
        _context.TeamInvites.RemoveRange(_context.TeamInvites.Where(i => i.InvitedByUserId == id || i.Email == user.Email));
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
        var field = await _context.Fields.FindAsync(id);
        if (field is null)
        {
            return null;
        }

        var images = await _context.FieldImages.Where(i => i.FieldId == id).OrderBy(i => i.Id).ToListAsync();
        var blockedSlots = await _context.FieldAvailabilities
            .Where(s => s.FieldId == id && s.Date >= DateTime.Today.AddDays(-1))
            .OrderBy(s => s.Date)
            .ThenBy(s => s.StartHour)
            .ToListAsync();

        return new FieldUpsertViewModel
        {
            Id = field.Id,
            Name = field.Name,
            Location = field.Location,
            PricePerHour = field.PricePerHour,
            ImageUrl = field.ImageUrl,
            PricingTier = field.PricingTier,
            TurfType = field.TurfType,
            MatchType = field.MatchType,
            Facilities = field.Facilities,
            OpeningHour = field.OpeningHour,
            ClosingHour = field.ClosingHour,
            IsActive = field.IsActive,
            ExistingImages = images,
            BlockedSlots = blockedSlots,
            AdditionalImageUrls = string.Join(Environment.NewLine, images.Select(i => i.ImageUrl))
        };
    }

    public Task<bool> FieldBelongsToOwnerAsync(int fieldId, int ownerId)
    {
        return _context.Fields.AnyAsync(f => f.Id == fieldId && f.OwnerId == ownerId);
    }

    public Task<bool> FieldImageBelongsToOwnerAsync(int imageId, int ownerId)
    {
        return _context.FieldImages.Include(i => i.Field).AnyAsync(i => i.Id == imageId && i.Field.OwnerId == ownerId);
    }

    public Task<bool> BlockedSlotBelongsToOwnerAsync(int slotId, int ownerId)
    {
        return _context.FieldAvailabilities.Include(s => s.Field).AnyAsync(s => s.Id == slotId && s.Field.OwnerId == ownerId);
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
        await SaveGalleryAsync(field.Id, model, webRootPath);
        return field;
    }

    public async Task AddBlockedSlotAsync(int fieldId, DateTime date, int startHour, int endHour, string reason)
    {
        if (endHour <= startHour)
        {
            throw new InvalidOperationException("End hour must be after start hour.");
        }

        _context.FieldAvailabilities.Add(new FieldAvailability
        {
            FieldId = fieldId,
            Date = date.Date,
            StartHour = startHour,
            EndHour = endHour,
            Reason = string.IsNullOrWhiteSpace(reason) ? "Unavailable" : reason
        });
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBlockedSlotAsync(int id)
    {
        var slot = await _context.FieldAvailabilities.FindAsync(id);
        if (slot is null)
        {
            return;
        }

        _context.FieldAvailabilities.Remove(slot);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteFieldImageAsync(int id)
    {
        var image = await _context.FieldImages.FindAsync(id);
        if (image is null)
        {
            return;
        }

        _context.FieldImages.Remove(image);
        await _context.SaveChangesAsync();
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
        _context.FieldImages.RemoveRange(_context.FieldImages.Where(i => i.FieldId == id));
        _context.FieldAvailabilities.RemoveRange(_context.FieldAvailabilities.Where(s => s.FieldId == id));
        _context.Fields.Remove(field);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBookingStatusAsync(int id, string status)
    {
        var booking = await _context.Bookings.FindAsync(id) ?? throw new InvalidOperationException("Booking not found.");
        booking.Status = status;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTeamAsync(int id)
    {
        var team = await _context.Teams.Include(t => t.Members).Include(t => t.Invites).FirstOrDefaultAsync(t => t.Id == id);
        if (team is null)
        {
            return;
        }

        var bookings = await _context.Bookings.Where(b => b.TeamId == id).ToListAsync();
        foreach (var booking in bookings)
        {
            booking.TeamId = null;
        }

        _context.TeamMembers.RemoveRange(team.Members);
        _context.TeamInvites.RemoveRange(team.Invites);
        _context.Teams.Remove(team);
        await _context.SaveChangesAsync();
    }

    public Task<Order?> GetOrderAsync(int id)
    {
        return _context.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p.ProductCategory)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task UpdateOrderStatusAsync(int id, string status, string paymentStatus)
    {
        var order = await _context.Orders.FindAsync(id) ?? throw new InvalidOperationException("Order not found.");
        order.Status = status;
        order.PaymentStatus = paymentStatus;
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

    private async Task SaveGalleryAsync(int fieldId, FieldUpsertViewModel model, string webRootPath)
    {
        var requestedUrls = model.AdditionalImageUrls
            .Split(new[] { "\r\n", "\n", ",", ";" }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var file in model.GalleryFiles.Where(file => file.Length > 0))
        {
            requestedUrls.Add(await SaveFileAsync(file, webRootPath, "uploads", "fields"));
        }

        if (!requestedUrls.Any())
        {
            return;
        }

        var existing = await _context.FieldImages.Where(i => i.FieldId == fieldId).ToListAsync();
        _context.FieldImages.RemoveRange(existing.Where(i => !requestedUrls.Contains(i.ImageUrl, StringComparer.OrdinalIgnoreCase)));

        var sort = 0;
        foreach (var url in requestedUrls)
        {
            var image = existing.FirstOrDefault(i => i.ImageUrl.Equals(url, StringComparison.OrdinalIgnoreCase));
            if (image is null)
            {
            _context.FieldImages.Add(new FieldImage { FieldId = fieldId, ImageUrl = url });
        }
        else
        {
            sort++;
        }
        }

        await _context.SaveChangesAsync();
    }

    private static async Task<string> SaveFileAsync(IFormFile file, string webRootPath, params string[] folders)
    {
        var uploads = Path.Combine(new[] { webRootPath }.Concat(folders).ToArray());
        Directory.CreateDirectory(uploads);
        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var filePath = Path.Combine(uploads, fileName);

        await using var stream = File.Create(filePath);
        await file.CopyToAsync(stream);

        return $"/{string.Join("/", folders)}/{fileName}";
    }
}
