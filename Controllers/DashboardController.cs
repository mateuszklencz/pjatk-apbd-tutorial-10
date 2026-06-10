using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task10.Data;
using Task10.Models;

namespace Task10.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    public IActionResult Index()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdStr == null) return RedirectToAction("Login", "Account");
        var userId = int.Parse(userIdStr);
        var notes = _db.UserNotes.Where(n => n.AppUserId == userId).ToList();
        return View(notes);
    }

    [HttpPost]
    public IActionResult AddNote(string title, string content)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdStr != null)
        {
            var userId = int.Parse(userIdStr);
            _db.UserNotes.Add(new UserNote { AppUserId = userId, Title = title, Content = content });
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
