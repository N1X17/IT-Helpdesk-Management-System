using ITHMS.Models;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ITHMS.Pages.Employee
{
    public class TicketDetailsModel : PageModel
    {
        public Ticket? Ticket { get; set; }

        public void OnGet(int id)
        {

            // TODO Phase 2:
            // Verify that the requested ticket belongs to
            // the currently logged-in Employee.
            //
            // If Ticket.UserId does not match the logged-in
            // Employee's UserId, deny access.
            //
            // For now, ticket details are displayed using
            // the ticket ID for development testing.

            Ticket = HelpdeskStore.GetTicket(id);
            if (Ticket == null)
            {
                ModelState.AddModelError("", "Ticket does not exist.");
            }
        }

    }
}
