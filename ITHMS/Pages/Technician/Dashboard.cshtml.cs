
using ITHMS.Data;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Technician
{
    public class DashboardModel : PageModel
    {
        private readonly HelpdeskDbContext _context;
        private readonly HelpdeskAppState _appState;

        public DashboardModel(
            HelpdeskDbContext context,
            HelpdeskAppState appState)
        {
            _context = context;
            _appState = appState;
        }

        public int AssignedCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }
        public int TotalVisits { get; set; }
        public string Announcement { get; set; } = "";

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 1);
            if (denied != null)
                return denied;

            int techId = HttpContext.Session
                .GetInt32("UserId")!.Value;

            // Application State (shared with the admin dashboard)
            TotalVisits = _appState.RecordDashboardVisit();
            Announcement = _appState.Announcement;

            try
            {
                var assignedTickets = _context.Tickets
                    .AsNoTracking()
                    .Where(t => t.AssignedTechnicianId == techId);

                AssignedCount = assignedTickets.Count();

                InProgressCount = assignedTickets.Count(t =>
                    t.Status == TicketStatus.InProgress);

                ResolvedCount = assignedTickets.Count(t =>
                    t.Status == TicketStatus.Resolved);
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Could not load statistics from the database.");
            }

            return Page();
        }
    }
}
