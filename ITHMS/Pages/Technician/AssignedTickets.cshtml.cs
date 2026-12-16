
using ITHMS.Data;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Technician
{
    public class AssignedTicketsModel : PageModel
    {
        private readonly HelpdeskDbContext _context;

        public AssignedTicketsModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        public List<TicketRow> Tickets { get; set; } = new();

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 1);
            if (denied != null)
                return denied;

            int techId = HttpContext.Session
                .GetInt32("UserId")!.Value;

            try
            {
                var ticketData = _context.Tickets
                    .AsNoTracking()
                    .Where(t => t.AssignedTechnicianId == techId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ThenByDescending(t => t.TicketId)
                    .Select(t => new
                    {
                        t.TicketId,
                        t.Title,
                        t.Category,
                        t.Priority,
                        t.Status,
                        t.CreatedAt
                    })
                    .ToList();

                Tickets = ticketData.Select(t => new TicketRow
                {
                    TicketId = t.TicketId,
                    Title = t.Title,
                    Category = t.Category,
                    Priority = t.Priority,
                    Status = t.Status,
                    CreatedAt = t.CreatedAt.LocalDateTime
                }).ToList();
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Could not load your tickets from the database.");
            }

            return Page();
        }
    }
}
