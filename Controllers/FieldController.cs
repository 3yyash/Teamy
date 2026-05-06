using Microsoft.AspNetCore.Mvc;
using MVC.Services;

namespace MVC.Controllers;

public class FieldController : Controller
{
    private readonly IFieldService _fieldService;

    public FieldController(IFieldService fieldService)
    {
        _fieldService = fieldService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _fieldService.GetFieldsAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var field = await _fieldService.GetFieldAsync(id);
        return field is null ? NotFound() : View(field);
    }
}
