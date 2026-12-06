using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design.Serialization;
using ITHMS.Models;
namespace ITHMS.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage ="Passowrd is required")]
        public string? Password { get; set; }
        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid) return;
            User? user = HelpdeskStore.ValidateLogin(Email!, Password!);

            if(user == null)
            {
                ModelState.AddModelError("", "Invalid email or passowrd");
                return;
            }

            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Email", user.Email);
            HttpContext.Session.SetInt32("UserRole", (int)user.Role);

            if (user.Role == UserRole.Employee) Response.Redirect("/Employee/Dashboard");
            else if (user.Role == UserRole.Technician) Response.Redirect("/Technician/Dashboard");
            else if (user.Role == UserRole.Administrator) Response.Redirect("/Admin/Dashboard");
        }
    }
}
