
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Services
{
    public static class AccessGuard
    {
        //Returns null if allowed, otherwise a redirect result.
        //Roles: 0 = Employee, 1 = Technician, 2 = Administrator
        public static IActionResult? Require(PageModel page, int requiredRole)
        {
            int? userId = page.HttpContext.Session.GetInt32("UserId");
            int? role = page.HttpContext.Session.GetInt32("UserRole");

            if (userId == null || role == null)
                return page.RedirectToPage("/Account/Login");

            if (role.Value != requiredRole)
                return page.RedirectToPage("/Account/AccessDenied");

            return null;
        }
    }
}