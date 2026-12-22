using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Models.ViewModels;
using ITHMS.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly HelpdeskDbContext _context;
        private readonly IMemoryCache _cache;

        public AccountController(HelpdeskDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                string email = model.Email!.Trim();

                var account = _context.UserAccounts
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Email == email);

                if (account == null)
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid email or password"
                    );
                    return View(model);
                }

                User? user = _context.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.UserId == account.UserId);

                if (user == null)
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid email or password"
                    );
                    return View(model);
                }

                var hasher = new PasswordHasher<User>();

                var result = hasher.VerifyHashedPassword(
                    user,
                    account.PasswordHash,
                    model.Password!
                );

                if (result == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid email or password"
                    );
                    return View(model);
                }

                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("FullName", user.FullName);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetInt32("UserRole", (int)user.Role);


                if (user.Role == UserRole.Employee)
                    return RedirectToAction("Dashboard", "Employee");

                if (user.Role == UserRole.Technician)
                    return RedirectToAction("Dashboard", "Technician");

                if (user.Role == UserRole.Administrator)
                    return RedirectToAction("Dashboard", "Admin");


                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex) when (
                ex is DbUpdateException ||
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to access the database. Please try again."
                );

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                User user = new User
                {
                    FullName = model.FullName!.Trim(),
                    Email = model.Email!.Trim(),
                    Role = UserRole.Employee
                };

                if (_context.Users.Any(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                    return View(model);
                }

                string username = user.Email.Split('@')[0];

                if (_context.UserAccounts.Any(a => a.Username == username))
                {
                    ModelState.AddModelError("Email", "This username is already taken.");
                    return View(model);
                }

                PasswordHasher<User> hasher = new PasswordHasher<User>();
                string passwordHash = hasher.HashPassword(user, model.Password!);

                using (var transaction = _context.Database.BeginTransaction())
                {
                    _context.Users.Add(user);
                    _context.SaveChanges();

                    UserAccount account = new UserAccount
                    {
                        UserId = user.UserId,
                        Username = username,
                        Email = user.Email,
                        PasswordHash = passwordHash
                    };

                    _context.UserAccounts.Add(account);
                    _context.SaveChanges();

                    transaction.Commit();
                }

                TempData["SuccessMsg"] = "Registration successful!";
                _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
                return RedirectToAction("Login");
            }
            catch (Exception ex) when (ex is DbUpdateException ||
                ex is Microsoft.Data.SqlClient.SqlException || ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Registration failed. Please try again."
                );

                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            try
            {
                var user = _context.Users.AsNoTracking()
                    .FirstOrDefault(u => u.UserId == userId.Value);
                if (user == null)
                {
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login");
                }
                return View(user);
            }
            catch (Exception ex) when (ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError("", "Unable to retrieve profile information.");
                return View();
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login");
            return View();
        }

        [HttpPost, ActionName("Logout")]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}
