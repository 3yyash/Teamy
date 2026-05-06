using Microsoft.AspNetCore.Mvc;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterAsync(model.Name, model.Email, model.Password, model.Role, model.Phone);
        if (!result.Succeeded || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Registration failed.");
            return View(model);
        }

        SignIn(result.User.Id, result.User.Name, result.User.Role);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _authService.LoginAsync(model.Email, model.Password);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        SignIn(user.Id, user.Name, user.Role);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginAjax(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { succeeded = false, error = "Please enter a valid email and password." });
        }

        var user = await _authService.LoginAsync(model.Email, model.Password);
        if (user is null)
        {
            return Json(new { succeeded = false, error = "Invalid email or password." });
        }

        SignIn(user.Id, user.Name, user.Role);
        return Json(new { succeeded = true, redirectUrl = Url.Action("Index", "Home") });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Toast"] = "You have been logged out.";
        return RedirectToAction("Index", "Home");
    }

    private void SignIn(int userId, string name, string role)
    {
        HttpContext.Session.SetInt32("UserId", userId);
        HttpContext.Session.SetString("UserName", name);
        HttpContext.Session.SetString("UserRole", role);
    }
}
