using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC.Data;
using MVC.Services;

namespace MVC.Controllers;

public class FieldController : Controller
{
    private readonly IFieldService _fieldService;
    private readonly TeamyDbContext _context;

    public FieldController(IFieldService fieldService, TeamyDbContext context)
    {
        _fieldService = fieldService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _fieldService.GetFieldsAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var field = await _fieldService.GetFieldAsync(id);
        ViewBag.Gallery = await _context.FieldImages.Where(image => image.FieldId == id).OrderBy(image => image.Id).ToListAsync();
        ViewBag.BlockedSlots = await _context.FieldAvailabilities.Where(slot => slot.FieldId == id && slot.Date >= DateTime.Today).OrderBy(slot => slot.Date).ThenBy(slot => slot.StartHour).Take(8).ToListAsync();
        return field is null ? NotFound() : View(field);
    }
}
