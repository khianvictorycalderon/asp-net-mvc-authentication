using System.Security.Claims;
using asp_net_mvc_authentication.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace asp_net_mvc_authentication.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly DemoState _demoState;

    public HomeController(IConfiguration configuration, DemoState demoState)
    {
        _configuration = configuration;
        _demoState = demoState;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(Dashboard));
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(Dashboard));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var username = _configuration["DefaultCredential:Username"];
        var email = _configuration["DefaultCredential:Email"];
        var password = _configuration["DefaultCredential:Password"];
        var firstName = _configuration["DefaultCredential:FirstName"] ?? string.Empty;
        var lastName = _configuration["DefaultCredential:LastName"] ?? string.Empty;
        var validIdentifier =
            (!string.IsNullOrEmpty(username) &&
             string.Equals(model.UsernameOrEmail, username, StringComparison.OrdinalIgnoreCase)) ||
            (!string.IsNullOrEmpty(email) &&
             string.Equals(model.UsernameOrEmail, email, StringComparison.OrdinalIgnoreCase));

        if (!validIdentifier || password is null || model.Password != password)
        {
            ModelState.AddModelError(string.Empty, "The username/email or password is incorrect.");
            return View(model);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, username ?? email ?? model.UsernameOrEmail),
            new Claim(ClaimTypes.Name, $"{firstName} {lastName}".Trim()),
            new Claim(ClaimTypes.GivenName, firstName),
            new Claim(ClaimTypes.Surname, lastName),
            new Claim(ClaimTypes.Email, email ?? string.Empty)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction(nameof(Dashboard));
    }

    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Dashboard()
    {
        var profile = _demoState.GetProfile();
        return View(new DashboardViewModel
        {
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Counter = _demoState.Counter
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }
}
