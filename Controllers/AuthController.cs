using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using MVC.Services;
using MVC.ViewModels;

namespace MVC.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController(IAuthService authService, IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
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
        if (string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientId"]) ||
            string.IsNullOrWhiteSpace(_configuration["Authentication:Google:ClientSecret"]))
        {
            TempData["Toast"] = "Google OAuth needs Authentication:Google:ClientId and ClientSecret in configuration.";
            return RedirectToAction(nameof(Login));
        }

        var properties = new AuthenticationProperties { RedirectUri = Url.Action(nameof(GoogleCallback)) };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet]
    public async Task<IActionResult> GoogleCallback()
    {
        var result = await HttpContext.AuthenticateAsync("ExternalGoogle");
        if (!result.Succeeded || result.Principal is null)
        {
            TempData["Toast"] = "Google sign-in could not be completed.";
            return RedirectToAction(nameof(Login));
        }

        var email = result.Principal.FindFirstValue(ClaimTypes.Email);
        var name = result.Principal.FindFirstValue(ClaimTypes.Name) ?? email;
        var subject = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var picture = result.Principal.FindFirstValue("picture") ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(subject))
        {
            TempData["Toast"] = "Google did not return a verified email.";
            return RedirectToAction(nameof(Login));
        }

        var user = await _authService.GetOrCreateGoogleUserAsync(email, name ?? email, subject, picture);
        await HttpContext.SignOutAsync("ExternalGoogle");
        SignIn(user.Id, user.Name, user.Role, true, user.Email);
        TempData["Toast"] = "Signed in with Google.";
        return RedirectToAction("Index", "Home");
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
