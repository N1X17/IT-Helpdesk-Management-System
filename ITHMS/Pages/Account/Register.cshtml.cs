using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ITHMS.Pages.Account
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [Required (ErrorMessage="Full name is required")]
        public string? FullName { get; set; }

        [BindProperty]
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

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!ModelState.IsValid) return;
            try
            {
                HelpdeskStore.RegisterEmployee(FullName, Email, Password);
                //state management (temp data)
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                Response.Redirect("/Account/Login");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return;
            }
        }
    }
}
