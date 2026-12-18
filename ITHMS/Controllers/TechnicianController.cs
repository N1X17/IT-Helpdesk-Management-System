
using ITHMS.Data;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ITHMS.Models;
using System.ComponentModel.DataAnnotations;
namespace ITHMS.Controllers
{
    public class TechnicianController : Controller
    {
        private readonly HelpdeskDbContext _context;
        private readonly HelpdeskAppState _appState;

        public TechnicianController(
            HelpdeskDbContext context,
            HelpdeskAppState appState)
        {
            _context = context;
            _appState = appState;
        }

        private IActionResult? CheckAccess()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            int? role = HttpContext.Session.GetInt32("UserRole");

            if (userId == null)
                return Redirect("/Account/Login");

            if (role != (int)UserRole.Technician)
                return Redirect("/Account/AccessDenied");

            return null;
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            var access = CheckAccess();
            if (access != null)
                return access;

            int techId = HttpContext.Session
                .GetInt32("UserId")!.Value;

            ViewBag.TotalVisits = _appState.RecordDashboardVisit();
            ViewBag.Announcement = _appState.Announcement;

            ViewBag.AssignedCount = 0;
            ViewBag.InProgressCount = 0;
            ViewBag.ResolvedCount = 0;

            try
            {
                var assignedTickets = _context.Tickets
                    .AsNoTracking()
                    .Where(t => t.AssignedTechnicianId == techId);

                ViewBag.AssignedCount = assignedTickets.Count();

                ViewBag.InProgressCount = assignedTickets.Count(
                    t => t.Status == TicketStatus.InProgress);

                ViewBag.ResolvedCount = assignedTickets.Count(
                    t => t.Status == TicketStatus.Resolved);
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Could not load statistics from the database.");
            }

            return View();
        }
        
        [HttpGet]
        public IActionResult AssignedTickets()
        {
            var access = CheckAccess();

            if (access != null)
                return access;

            int techId = HttpContext.Session
                .GetInt32("UserId")!.Value;

            List<TicketRow> tickets = new();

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

                tickets = ticketData.Select(t => new TicketRow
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

            return View(tickets);
        }
        
        
[HttpGet]
public IActionResult TicketDetails(int id)
{
    var access = CheckAccess();
    if (access != null)
        return access;

    int techId = HttpContext.Session.GetInt32("UserId")!.Value;

    try
    {
        LoadTicketDetails(id, techId);
    }
    catch (Exception ex) when (
        ex is Microsoft.Data.SqlClient.SqlException ||
        ex is InvalidOperationException)
    {
        ModelState.AddModelError(
            "",
            "Could not load the ticket from the database.");
    }

    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult AddComment(
    int id,
    [Required(ErrorMessage = "Please enter a comment message.")]
    [StringLength(1000, ErrorMessage = "The comment must not exceed 1000 characters.")]
    string? message)
{
    var access = CheckAccess();
    if (access != null)
        return access;

    int techId = HttpContext.Session.GetInt32("UserId")!.Value;

    try
    {
        LoadTicketDetails(id, techId);

        var ticket = ViewBag.Ticket as TicketRow;

        if (ticket == null)
            return View("TicketDetails");

        if (ticket.Status == TicketStatus.Closed)
        {
            ModelState.AddModelError(
                "",
                "Comments cannot be added to a closed ticket.");

            return View("TicketDetails");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            ModelState.AddModelError(
                "message",
                "Please enter a comment message.");
        }

        if (!ModelState.IsValid)
            return View("TicketDetails");

        // Recheck assignment before saving the comment.
        bool stillAssigned = _context.Tickets.Any(t =>
            t.TicketId == id &&
            t.AssignedTechnicianId == techId &&
            t.Status != TicketStatus.Closed);

        if (!stillAssigned)
        {
            ModelState.AddModelError(
                "",
                "This ticket is no longer available for comments.");

            return View("TicketDetails");
        }

        TicketComment comment = new TicketComment
        {
            TicketId = id,
            UserId = techId,
            Message = message!.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.TicketComments.Add(comment);
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Comment added successfully.";

        return RedirectToAction("TicketDetails", new { id });
    }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is Microsoft.Data.SqlClient.SqlException)
        {
            ModelState.AddModelError(
                "",
                "A database error occurred. Please try again.");

            return View("TicketDetails");
        }
    }

    private void LoadTicketDetails(int id, int techId)
    {
        ViewBag.Ticket = null;
        ViewBag.Comments = new List<CommentRow>();

        var ticketData = (
            from t in _context.Tickets.AsNoTracking()
            join creator in _context.Users.AsNoTracking()
                on t.UserId equals creator.UserId
            where t.TicketId == id &&
                  t.AssignedTechnicianId == techId
            select new
            {
                Ticket = t,
                CreatedByName = creator.FullName
            }
        ).FirstOrDefault();

        if (ticketData == null)
            return;

        string? technicianName = _context.Users
            .AsNoTracking()
            .Where(u => u.UserId == techId)
            .Select(u => u.FullName)
            .FirstOrDefault();

        ViewBag.Ticket = new TicketRow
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

        ViewBag.Comments = commentData.Select(c => new CommentRow
        {
            CommentId = c.CommentId,
            UserId = c.UserId,
            AuthorName = c.AuthorName,
            Message = c.Message,
            CreatedAt = c.CreatedAt.LocalDateTime
        }).ToList();
    }


    }
}
