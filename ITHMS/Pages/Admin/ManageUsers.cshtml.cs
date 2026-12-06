using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ITHMS.Pages.Admin
{
    public class ManageUsersModel : PageModel
    {
        public string? SearchTerm { get; set; }
        public UserRole? FilterRole { get; set; }
        public List<User> Users { get; set; } = new List<User>();
        [BindProperty]
        [Required(ErrorMessage ="Full Name is required")]
        public string? FullName { get; set; }
        [BindProperty]
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public string? Email   { get; set; }
        [BindProperty]
        [Required(ErrorMessage ="Password is required")]
        [MinLength(6,ErrorMessage ="Password must be at least 6 characters")]
        public string? Password { get; set; }
        [BindProperty]
        public UserRole Role { get; set; }


        public void OnGet(string? searchTerm, UserRole? filterRole)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 2)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            // TODO Phase 2:
            // Verify that the logged-in user is an Administrator before displaying users.

            SearchTerm = searchTerm;
            FilterRole = filterRole;
            Users = HelpdeskStore.GetUsers();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                //search by name or email
                SearchTerm = SearchTerm.Trim().ToLower();
                Users = Users.Where(u =>
                    u.FullName.ToLower().Contains(SearchTerm) ||
                    u.Email.ToLower().Contains(SearchTerm)).ToList();
            }
            if (FilterRole.HasValue)
            {
                //search by role
                Users = Users.Where(u => u.Role == FilterRole.Value).ToList();
            }
        }

        public void OnPostCreateUser()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 2)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            if (!ModelState.IsValid)
            {
                OnGet(null, null);
                return;
            }
            try
            {
                HelpdeskStore.CreateUser(FullName, Email, Password, Role);
                Response.Redirect("/Admin/ManageUsers");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                OnGet(null, null);
            }
        }
    }
}
