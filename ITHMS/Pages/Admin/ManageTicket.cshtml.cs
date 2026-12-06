using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;

namespace ITHMS.Pages.Admin
{
    public class ManageTicketsModel : PageModel
    {
        public List<Ticket> Tickets { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public TicketStatus? FilterStatus { get; set; }

        [BindProperty(SupportsGet = true)]
        public TicketPriority? FilterPriority { get; set; }

        [TempData]
        public string? FeedbackMessage { get; set; }

        public void OnGet()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 2)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            // TODO Phase 2:
            // Verify that the logged-in user is an Administrator.
            // Only Administrators should access this page.

            var query = HelpdeskStore.GetTickets().AsQueryable();

            if (!string.IsNullOrEmpty(SearchTerm))
            {
                query = query.Where(t => t.Title.Contains(SearchTerm) || t.Description.Contains(SearchTerm));
            }

            if (FilterStatus.HasValue)
            {
                query = query.Where(t => t.Status == FilterStatus.Value);
            }

            if (FilterPriority.HasValue)
            {
                query = query.Where(t => t.Priority == FilterPriority.Value);
            }

            Tickets = query.ToList();
        }

        public void OnPostUpdate(int id, int? assignedTechnicianId, TicketStatus status, TicketPriority priority)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 2)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }
            // TODO Phase 2:
            // Verify that the logged-in user is an Administrator before allowing ticket modifications.

            var ticket = HelpdeskStore.GetTicket(id);
            if (ticket == null)
            {
                ModelState.AddModelError("", "Ticket does not exist.");
                OnGet(); //to reload the page's data
                return;
            }

            try
            {
                if (assignedTechnicianId.HasValue)
                {
                    HelpdeskStore.AssignTechnician(id, assignedTechnicianId.Value);
                }

                HelpdeskStore.UpdateStatus(id, status);
                ticket.Priority = priority;
                Response.Redirect("/Admin/ManageTickets");
                return;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                OnGet();
            }

        }
    }
}