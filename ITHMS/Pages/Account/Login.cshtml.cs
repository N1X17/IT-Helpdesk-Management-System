
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ITHMS.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        private readonly HelpdeskDbContext _context;

        public LoginModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                string email = Email!.Trim();

                var account = _context.UserAccounts
                    .AsNoTracking()
                    .FirstOrDefault(a => a.Email == email);

                if (account == null)
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid email or password"
                    );
                    return Page();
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
                    return Page();
                }

                var hasher = new PasswordHasher<User>();

                var result = hasher.VerifyHashedPassword(
                    user,
                    account.PasswordHash,
                    Password!
                );

                if (result == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid email or password"
                    );
                    return Page();
                }

                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("FullName", user.FullName);
                HttpContext.Session.SetString("Email", user.Email);
                HttpContext.Session.SetInt32("UserRole", (int)user.Role);

               
                if (user.Role == UserRole.Employee)
                    return Redirect("/mvc/Employee/Dashboard");

                if (user.Role == UserRole.Technician)
                    return Redirect("/mvc/Technician/Dashboard");

                if (user.Role == UserRole.Administrator)
                    return Redirect("/mvc/Admin/Dashboard");


                return Redirect("/");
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

                return Page();
            }
        }
    }
}
