
using System.ComponentModel.DataAnnotations;
using ITHMS.Data;
using ITHMS.Models;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Admin
{
    public class TicketDetailsModel : PageModel
    {
        private readonly HelpdeskDbContext _context;

        public TicketDetailsModel(HelpdeskDbContext context)
        {
            _context = context;
        }

        public TicketRow? Ticket { get; set; }
        public List<CommentRow> Comments { get; set; } = new();

        [BindProperty]
        [Required(ErrorMessage = "Please enter a comment message.")]
        [StringLength(1000, ErrorMessage = "The comment must not exceed 1000 characters.")]
        public string? Message { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public IActionResult OnGet(int id)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null)
                return denied;

            LoadTicket(id);
            return Page();
        }

        public IActionResult OnPostAddComment(int id)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null)
                return denied;

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            try
            {
                LoadTicket(id);

                if (Ticket == null)
                    return Page();

                if (Ticket.Status == TicketStatus.Closed)
                {
                    ModelState.AddModelError(
                        "",
                        "Comments cannot be added to a closed ticket.");

                    return Page();
                }

                if (!ModelState.IsValid)
                    return Page();

                var comment = new TicketComment
                {
                    TicketId = id,
                    UserId = userId,
                    Message = Message!.Trim(),
                    CreatedAt = DateTimeOffset.UtcNow
                };

                _context.TicketComments.Add(comment);
                _context.SaveChanges();

                SuccessMessage = "Comment added successfully.";

                return RedirectToPage(new { id });
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "A database error occurred. Please try again.");

                return Page();
            }
        }

        private void LoadTicket(int id)
        {
            try
            {
                var ticketData = (
                    from t in _context.Tickets.AsNoTracking()
                    join creator in _context.Users.AsNoTracking()
                        on t.UserId equals creator.UserId
                    where t.TicketId == id
                    select new
                    {
                        Ticket = t,
                        CreatedByName = creator.FullName
                    }
                ).FirstOrDefault();

                if (ticketData == null)
                    return;

                string? technicianName = null;

                if (ticketData.Ticket.AssignedTechnicianId.HasValue)
                {
                    technicianName = _context.Users
                        .AsNoTracking()
                        .Where(u =>
                            u.UserId ==
                            ticketData.Ticket.AssignedTechnicianId.Value)
                        .Select(u => u.FullName)
                        .FirstOrDefault();
                }

                Ticket = new TicketRow
                {
                    TicketId = ticketData.Ticket.TicketId,
                    Title = ticketData.Ticket.Title,
                    Description = ticketData.Ticket.Description,
                    Category = ticketData.Ticket.Category,
                    Priority = ticketData.Ticket.Priority,
                    Status = ticketData.Ticket.Status,
                    CreatedAt = ticketData.Ticket.CreatedAt.LocalDateTime,
                    UserId = ticketData.Ticket.UserId,
                    CreatedByName = ticketData.CreatedByName,
                    AssignedTechnicianId =
                        ticketData.Ticket.AssignedTechnicianId,
                    TechnicianName = technicianName
                };

                var commentData = (
                    from c in _context.TicketComments.AsNoTracking()
                    join u in _context.Users.AsNoTracking()
                        on c.UserId equals u.UserId
                    where c.TicketId == id
                    orderby c.CreatedAt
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
                ModelState.AddModelError(
                    "",
                    "Could not load the ticket from the database.");
            }
        }
    }
}
