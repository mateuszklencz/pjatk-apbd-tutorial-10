using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task10.Data;
using Task10.Models;

namespace Task10.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    public AccountController(AppDbContext db) => _db = db;

    [HttpGet] public IActionResult Register() => View();
    
    [HttpPost]
    public IActionResult Register(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || password.Length < 8)
        {
            ViewBag.Error = "Email and Password (>7 chars) required.";
            return View();
        }
        if (_db.AppUsers.Any(u => u.Email == email))
        {
            ViewBag.Error = "User exists.";
            return View();
        }
        _db.AppUsers.Add(new AppUser { Email = email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(password) });
        _db.SaveChanges();
        return RedirectToAction("Login");
    }

    [HttpGet] public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = _db.AppUsers.FirstOrDefault(u => u.Email == email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            ViewBag.Error = "Invalid credentials.";
            return View();
        }
        var claims = new List<Claim> 
        { 
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), 
            new Claim(ClaimTypes.Email, user.Email), 
            new Claim(ClaimTypes.Role, user.Role) 
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
