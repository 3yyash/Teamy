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
        return View(new LoginViewModel
        {
            Email = Request.Cookies["TeamyRememberEmail"] ?? string.Empty,
            RememberMe = Request.Cookies.ContainsKey("TeamyRememberEmail")
        });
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

        SignIn(user.Id, user.Name, user.Role, model.RememberMe, user.Email);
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

        SignIn(user.Id, user.Name, user.Role, model.RememberMe, user.Email);
        return Json(new { succeeded = true, redirectUrl = Url.Action("Index", "Home") });
    }

    [HttpGet]
    public IActionResult GoogleLogin()
    {
        TempData["Toast"] = "Google Sign-In is ready for OAuth configuration. Add Google ClientId and ClientSecret to enable it.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Toast"] = "You have been logged out.";
        return RedirectToAction("Index", "Home");
    }

    private void SignIn(int userId, string name, string role, bool rememberMe = false, string? email = null)
    {
        HttpContext.Session.SetInt32("UserId", userId);
        HttpContext.Session.SetString("UserName", name);
        HttpContext.Session.SetString("UserRole", role);

        if (rememberMe && !string.IsNullOrWhiteSpace(email))
        {
            Response.Cookies.Append("TeamyRememberEmail", email, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = true,
                SameSite = SameSiteMode.Lax
            });
        }
        else
        {
            Response.Cookies.Delete("TeamyRememberEmail");
        }
    }
}
