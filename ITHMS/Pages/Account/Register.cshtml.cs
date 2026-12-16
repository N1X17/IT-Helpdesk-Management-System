using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using ITHMS.Models;
using ITHMS.Data;
using ITHMS.Models.Enums;

namespace ITHMS.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [StringLength(80)]
        [Required (ErrorMessage="Full name is required")]
        public string? FullName { get; set; }

        [BindProperty]
        [StringLength(120)]
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress (ErrorMessage ="Enter a valid email address")]
        public string? Email { get; set; }

        [BindProperty]
        [Required (ErrorMessage ="Password is required")]
        [MinLength(6, ErrorMessage ="Password must be at least 6 characters")]
        public string? Password { get; set; }

        [BindProperty]
        [Required (ErrorMessage ="Please confirm your password")]
        [Compare("Password", ErrorMessage ="Passwords do not match")]
        public string? ConfirmPassword { get; set; }

        
        private readonly HelpdeskDbContext _context;

        public RegisterModel(HelpdeskDbContext context)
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

            User user = new User
            {
                FullName = FullName!.Trim(),
                Email = Email!.Trim(),
                Role = UserRole.Employee
            };

            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return Page();
            }

            string username = user.Email.Split('@')[0];

            if (_context.UserAccounts.Any(a => a.Username == username))
            {
                ModelState.AddModelError("Email", "This username is already taken.");
                return Page();
            }

            PasswordHasher<User> hasher = new PasswordHasher<User>();
            string passwordHash = hasher.HashPassword(user, Password!);

            try
            {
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
                return Redirect("/Account/Login");
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Registration failed. Please try again."
                );

                return Page();
            }
        }

    }
}
