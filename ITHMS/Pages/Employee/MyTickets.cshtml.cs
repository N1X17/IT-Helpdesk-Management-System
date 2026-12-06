using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;

namespace ITHMS.Pages.Employee
{
    public class MyTicketsModel : PageModel
    {
        public List<Ticket> Tickets = new List<Ticket>();

        public void OnGet()
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            if (currentUserId == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 0)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
            Tickets = HelpdeskStore.GetTickets().Where(t => t.UserId == currentUserId).ToList();
        }
    }
}
