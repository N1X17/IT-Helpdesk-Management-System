
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Employee
{
    public class TicketDetailsModel : PageModel
    {
        public Ticket? Ticket { get; set; }
        public string? Message { get; set; }
        public List<CommentRow> Comments = new List<CommentRow>();

        private readonly HelpdeskDbContext _context;

        public TicketDetailsModel(HelpdeskDbContext context)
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

            if (!int.TryParse(Request.Query["id"], out int id))
            {
                ModelState.AddModelError("", "Invalid ticket ID");
                return Page();
            }

            try
            {
                Ticket = _context.Tickets
                    .AsNoTracking()
                    .FirstOrDefault(t =>
                        t.TicketId == id &&
                        t.UserId == currentUserId.Value);

                if (Ticket == null)
                {
                    Message = "Ticket does not exist or does not belong to you";
                    return Page();
                }

                var commentData = (
                    from c in _context.TicketComments.AsNoTracking()
                    join u in _context.Users.AsNoTracking()
                        on c.UserId equals u.UserId
                    where c.TicketId == id
                    orderby c.CreatedAt, c.CommentId
                    select new
                    {
                        c.CommentId,
                        c.UserId,
                        AuthorName = u.FullName,
                        c.Message,
                        c.CreatedAt
                    }
                ).ToList();

                Comments = commentData.Select(c => new CommentRow
                {
                    CommentId = c.CommentId,
                    UserId = c.UserId,
                    AuthorName = c.AuthorName,
                    Message = c.Message,
                    CreatedAt = c.CreatedAt.LocalDateTime
                }).ToList();
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                Ticket = null;
                Comments.Clear();
                Message = "Error retrieving ticket details";
            }

            return Page();
        }
    }
}
