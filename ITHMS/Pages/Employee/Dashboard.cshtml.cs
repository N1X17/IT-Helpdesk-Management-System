using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Employee
{
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 0)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
            // TODO Phase 2:
            // Retrieve the logged-in Employee's UserId.
            // Use it to calculate:
            // 1. Total tickets submitted by this employee.
            // 2. Open tickets belonging to this employee.
            // 3. Resolved tickets belonging to this employee.
        }
    }
}
