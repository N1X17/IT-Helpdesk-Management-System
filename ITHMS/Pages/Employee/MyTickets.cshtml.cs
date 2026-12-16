using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Employee
{
    public class MyTicketsModel : PageModel
    {
        public List<Ticket> Tickets = new List<Ticket>();
        public string? Message { get; set; }

        private readonly HelpdeskDbContext _context;

        public MyTicketsModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            int? currentUserId =
                HttpContext.Session.GetInt32("UserId");

            if (currentUserId == null)
                return Redirect("/Account/Login");

            if (HttpContext.Session.GetInt32("UserRole") !=
                (int)UserRole.Employee)
                return Redirect("/Account/AccessDenied");

            try
            {
                Tickets = _context.Tickets
                    .AsNoTracking()
                    .Where(t => t.UserId == currentUserId.Value)
                    .OrderByDescending(t => t.TicketId)
                    .ToList();
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                Tickets.Clear();
                Message = "Error retrieving tickets";
            }

            return Page();
        }
    }
}