
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ITHMS.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        public string? SearchTerm { get; set; }
        public UserRole? FilterRole { get; set; }
        public List<User> Users { get; set; } = new();

        [BindProperty]
        [StringLength(80)]
        [Required(ErrorMessage = "Full Name is required")]
        public string? FullName { get; set; }

        [BindProperty]
        [StringLength(120)]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string? Password { get; set; }

        [BindProperty]
        public UserRole Role { get; set; }

        private readonly HelpdeskDbContext _context;

        public ManageUsersModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        private List<User> GetUsers()
        {
            return _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .ToList();
        }

        public IActionResult OnGet(
            string? searchTerm,
            UserRole? filterRole)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return Redirect("/Account/Login");

            if (HttpContext.Session.GetInt32("UserRole") !=
                (int)UserRole.Administrator)
                return Redirect("/Account/AccessDenied");

            SearchTerm = searchTerm;
            FilterRole = filterRole;

            try
            {
                var query = _context.Users.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                {
                    string term = SearchTerm.Trim().ToLower();

                    query = query.Where(u =>
                        u.FullName.ToLower().Contains(term) ||
                        u.Email.ToLower().Contains(term));
                }

                if (FilterRole.HasValue)
                {
                    query = query.Where(u =>
                        u.Role == FilterRole.Value);
                }

                Users = query.OrderBy(u => u.UserId).ToList();
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to retrieve users from database");
            }

            return Page();
        }

        public IActionResult OnPostCreateUser()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return Redirect("/Account/Login");

            if (HttpContext.Session.GetInt32("UserRole") !=
                (int)UserRole.Administrator)
                return Redirect("/Account/AccessDenied");

            if (!Enum.IsDefined(typeof(UserRole), Role))
                ModelState.AddModelError("", "Invalid user role");

            if (!ModelState.IsValid)
            {
                LoadUsers();
                return Page();
            }

            string email = Email!.Trim();

            if (_context.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered.");
                LoadUsers();
                return Page();
            }

            string username = email.Split('@')[0];

            if (_context.UserAccounts.Any(a => a.Username == username))
            {
                ModelState.AddModelError(
                    "Email",
                    "This username is already taken.");
                LoadUsers();
                return Page();
            }

            try
            {
                User user = new User
                {
                    FullName = FullName!.Trim(),
                    Email = email,
                    Role = Role
                };

                var hasher = new PasswordHasher<User>();
                string hash = hasher.HashPassword(user, Password!);

                using (var transaction =
                    _context.Database.BeginTransaction())
                {
                    _context.Users.Add(user);
                    _context.SaveChanges();

                    UserAccount account = new UserAccount
                    {
                        UserId = user.UserId,
                        Username = username,
                        Email = email,
                        PasswordHash = hash
                    };

                    _context.UserAccounts.Add(account);
                    _context.SaveChanges();

                    transaction.Commit();
                }

                return Redirect("/Admin/ManageUsers");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to create user. Please try again!");

                LoadUsers();
                return Page();
            }
        }

        private void LoadUsers()
        {
            try
            {
                Users = GetUsers();
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to retrieve users from database");
            }
        }
    }
}
