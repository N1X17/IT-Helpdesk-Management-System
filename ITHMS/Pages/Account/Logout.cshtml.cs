using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public string DashboardPage { get; set; } = "/Index";
        public void OnGet()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            int? role = HttpContext.Session.GetInt32("UserRole");
            
            if (role == 0)
                DashboardPage = "/mvc/Employee/Dashboard";
            else if (role == 1)
                DashboardPage = "/mvc/Technician/Dashboard";
            else if (role == 2)
                DashboardPage = "/mvc/Admin/Dashboard";

        }

        public void OnPost()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            HttpContext.Session.Clear();
            Response.Redirect("/Index");
        }

    }
}
