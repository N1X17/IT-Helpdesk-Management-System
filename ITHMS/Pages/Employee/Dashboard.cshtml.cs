using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ITHMS.Data;
using ITHMS.Models.Enums;

namespace ITHMS.Pages.Employee
{
    public class DashboardModel : PageModel
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public string? Message { get; set; }

        private readonly HelpdeskDbContext _context;

        public DashboardModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return Redirect("/Account/Login");

            if (HttpContext.Session.GetInt32("UserRole") !=
                (int)UserRole.Employee)
                return Redirect("/Account/AccessDenied");

            try
            {
                var tickets = _context.Tickets
                    .AsNoTracking()
                    .Where(t => t.UserId == userId.Value);

                TotalTickets = tickets.Count();

                OpenTickets = tickets.Count(t => (int)t.Status == 0);

                ResolvedTickets = tickets.Count(t => (int)t.Status == 2);
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                Message = "Error retrieving tickets statistics";
            }

            return Page();
        }
    }
}