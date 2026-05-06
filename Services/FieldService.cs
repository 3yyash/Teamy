using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Models;

namespace MVC.Services;

public interface IFieldService
{
    Task<List<Field>> GetFieldsAsync();
    Task<Field?> GetFieldAsync(int id);
    Task<int> CountAsync();
}

public class FieldService : IFieldService
{
    private readonly TeamyDbContext _context;

    public FieldService(TeamyDbContext context)
    {
        _context = context;
    }

    public Task<List<Field>> GetFieldsAsync()
    {
        return _context.Fields
            .Include(field => field.Owner)
            .Include(field => field.Bookings)
            .OrderBy(field => field.Name)
            .ToListAsync();
    }

    public Task<Field?> GetFieldAsync(int id)
    {
        return _context.Fields
            .Include(field => field.Owner)
            .Include(field => field.Bookings)
            .FirstOrDefaultAsync(field => field.Id == id);
    }

    public Task<int> CountAsync()
    {
        return _context.Fields.CountAsync();
    }
}
