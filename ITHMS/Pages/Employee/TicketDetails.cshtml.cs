using ITHMS.Models;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Employee
{
    public class TicketDetailsModel : PageModel
    {
        public Ticket? Ticket { get; set; }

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

            if (!int.TryParse(Request.Query["id"], out int id))
            {
                ModelState.AddModelError("", "Invalid ticket ID");
                return;
            }

            Ticket = HelpdeskStore.GetTicket(id);
            if (Ticket == null)
            {
                ModelState.AddModelError("", "Ticket does not exist.");
                return;
            }
            if (Ticket.UserId != currentUserId)
            {
                Ticket = null;
                Response.Redirect("/Account/AccessDenied");
            }
        }

    }
}
