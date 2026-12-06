using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Technician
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
            if (HttpContext.Session.GetInt32("UserRole") != 1)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
            // TODO Phase 2:
            // Retrieve the logged-in Technician's UserId.
            // Calculate dashboard statistics for tickets
            // assigned to that technician:
            // 1. Total assigned tickets.
            // 2. Tickets in progress.
            // 3. Resolved tickets.
        }
    }
}
