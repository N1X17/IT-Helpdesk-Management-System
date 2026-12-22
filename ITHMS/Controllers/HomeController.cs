using System.Diagnostics;
using ITHMS.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ITHMS.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (HttpContext.Session.GetInt32("UserId") != null)
        {
            int? role = HttpContext.Session.GetInt32("UserRole");
            if (role == (int)UserRole.Employee) return RedirectToAction("Dashboard", "Employee");
            if (role == (int)UserRole.Technician) return RedirectToAction("Dashboard", "Technician");
            if (role == (int)UserRole.Administrator) return RedirectToAction("Dashboard", "Admin");
        }
        return View();
    }

    [HttpGet]
    public IActionResult About() => View();

    [HttpGet]
    public IActionResult Help() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
