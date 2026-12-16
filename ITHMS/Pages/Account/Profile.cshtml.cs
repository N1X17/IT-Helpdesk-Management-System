using ITHMS.Data;
using ITHMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Account
{
    public class ProfileModel : PageModel
    {
        public User? CurrentUser { get; set; }

        private readonly HelpdeskDbContext _context;

        public ProfileModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return Redirect("/Account/Login");

            try
            {
                CurrentUser = _context.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.UserId == userId.Value);

                if (CurrentUser == null)
                {
                    HttpContext.Session.Clear();
                    return Redirect("/Account/Login");
                }
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to retrieve profile information"
                );
            }

            return Page();
        }
    }
}