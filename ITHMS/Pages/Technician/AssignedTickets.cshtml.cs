using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models.Enums;
using ITHMS.Models;
using ITHMS.Services;

namespace ITHMS.Pages.Technician
{
    public class AssignedTicketsModel : PageModel
    {
        public List<Ticket> Tickets { get; set; } = new List<Ticket>();
        public void OnGet()
        {
            // TODO Phase 2:
            // Retrieve the currently logged-in Technician's UserId.
            // Display only tickets assigned to that technician.
            //
            // Future filtering:
            // Tickets = HelpdeskStore.GetTickets()
            //     .Where(t => t.AssignedTechnicianId == currentUserId)
            //     .ToList();

            // For now, display all tickets for testing.
            Tickets = HelpdeskStore.GetTickets();
        }
    }
}
