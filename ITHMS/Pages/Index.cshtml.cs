using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
            int? role = HttpContext.Session.GetInt32("UserRole");
            if (role == 0) Response.Redirect("/Employee/Dashboard");
            else if (role == 1) Response.Redirect("/Technician/Dashboard");
            else if (role == 2) Response.Redirect("/Admin/Dashboard");
        }
    }
}
