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
            // TODO Phase 2:
            // Get the currently logged-in Employee's UserId.
            // Filter tickets to display only those created
            // by that employee.
            //
            // Example future condition:
            // .Where(t => t.UserId == currentUserId)

            // For now, display all tickets for page testing.
            Tickets = HelpdeskStore.GetTickets();
        }
    }
}
