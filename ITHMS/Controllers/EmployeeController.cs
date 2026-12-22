using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ITHMS.Data;
using ITHMS.Models.Enums;
using ITHMS.Models;
using ITHMS.Services;
using Microsoft.Extensions.Caching.Memory;
namespace ITHMS.Controllers
{
    public class EmployeeController : Controller
    {

        
        private readonly HelpdeskDbContext _context;
        private readonly IMemoryCache _cache;

        public EmployeeController(
            HelpdeskDbContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }


        private IActionResult? CheckAccess()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            int? role = HttpContext.Session.GetInt32("UserRole");

            if (userId == null)
                return Redirect("/Account/Login");

            if (role != (int)UserRole.Employee)
                return Redirect("/Account/AccessDenied");

            return null;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var access = CheckAccess();
            if (access != null) return access;

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var tickets = _context.Tickets
                .Where(t => t.UserId == userId);

            ViewBag.TotalTickets = await tickets.CountAsync();

            ViewBag.OpenTickets = await tickets
                .CountAsync(t => t.Status == TicketStatus.Open);

            ViewBag.ResolvedTickets = await tickets
                .CountAsync(t => t.Status == TicketStatus.Resolved);

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> MyTickets(string? searchTerm)
        {
            var access = CheckAccess();
            if (access != null) return access;

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var query = _context.Tickets.AsNoTracking()
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim();
                bool isStatus = Enum.TryParse<TicketStatus>(term, true, out var status)
                    && Enum.IsDefined(status);
                query = query.Where(t => t.Title.Contains(term) ||
                    t.Description.Contains(term) || t.Category.Contains(term) ||
                    (isStatus && t.Status == status));
            }

            ViewBag.SearchTerm = searchTerm;
            var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

            return View(tickets);
        }
        
        [HttpGet]
        public IActionResult TicketDetails(int id)
        {
            var access = CheckAccess();
            if (access != null) return access;

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var ticket = _context.Tickets
                .AsNoTracking()
                .FirstOrDefault(t =>
                    t.TicketId == id &&
                    t.UserId == userId);

            if (ticket == null)
                return NotFound("Ticket does not exist or does not belong to you.");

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

            ViewBag.Comments = commentData.Select(c => new CommentRow
            {
                CommentId = c.CommentId,
                UserId = c.UserId,
                AuthorName = c.AuthorName,
                Message = c.Message,
                CreatedAt = c.CreatedAt.LocalDateTime
            }).ToList();

            return View(ticket);
        }

        
        
[HttpGet]
public IActionResult CreateTicket()
{
    var access = CheckAccess();
    if (access != null) return access;

    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult CreateTicket(
    string title,
    string description,
    TicketPriority priority,
    string category)
{
    var access = CheckAccess();
    if (access != null) return access;

    if (!ModelState.IsValid || !Request.Form.ContainsKey("priority"))
    {
        ViewBag.Message = "Invalid form input.";
        return View();
    }

    if (string.IsNullOrWhiteSpace(title))
        ViewBag.Message = "Ticket title is required.";
    else if (title.Trim().Length < 5 || title.Trim().Length > 100)
        ViewBag.Message = "Title must be between 5 and 100 characters.";
    else if (string.IsNullOrWhiteSpace(description))
        ViewBag.Message = "Ticket Description is required.";
    else if (description.Trim().Length < 10 ||
             description.Trim().Length > 2000)
        ViewBag.Message = "Description must be between 10 and 2000 characters.";
    else if (!Enum.IsDefined(typeof(TicketPriority), priority))
        ViewBag.Message = "Invalid ticket priority.";
    else if (category != "Hardware" &&
             category != "Software" &&
             category != "Network" &&
             category != "Account" && category != "Other")
        ViewBag.Message = "Please select a valid category.";
    else
    {
        try
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            Ticket ticket = new Ticket
            {
                Title = title.Trim(),
                Description = description.Trim(),
                Category = category,
                Priority = priority,
                Status = TicketStatus.Open,
                CreatedAt = DateTimeOffset.UtcNow,
                UserId = userId
            };

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

            ViewBag.Message = "Ticket created successfully.";
        }
        catch (DbUpdateException)
        {
            ViewBag.Message = "Error creating ticket.";
        }
    }

    return View();
    
    
    
            }


[HttpGet]
public IActionResult EditTicket(int id)
{
    var access = CheckAccess();
    if (access != null)
        return access;

    int userId = HttpContext.Session
        .GetInt32("UserId")!.Value;

    var ticket = _context.Tickets
        .AsNoTracking()
        .FirstOrDefault(t =>
            t.TicketId == id &&
            t.UserId == userId);

    if (ticket == null)
        return NotFound(
            "Ticket does not exist or does not belong to you.");

    return View(ticket);
}



[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult EditTicket(
    int id,
    string title,
    string description,
    TicketPriority priority,
    string category)
{
    var access = CheckAccess();
    if (access != null)
        return access;

    int userId = HttpContext.Session
        .GetInt32("UserId")!.Value;

    var ticket = _context.Tickets
        .FirstOrDefault(t =>
            t.TicketId == id &&
            t.UserId == userId);

    if (ticket == null)
        return NotFound(
            "Ticket does not exist or does not belong to you.");

    if (ticket.Status != TicketStatus.Open)
    {
        ModelState.AddModelError(
            "",
            "Only open tickets can be edited.");

        return View(ticket);
    }

    if (string.IsNullOrWhiteSpace(title) ||
        title.Trim().Length < 5 ||
        title.Trim().Length > 100)
    {
        ModelState.AddModelError(
            "",
            "Title must be between 5 and 100 characters.");
    }

    if (string.IsNullOrWhiteSpace(description) ||
        description.Trim().Length < 10 ||
        description.Trim().Length > 2000)
    {
        ModelState.AddModelError(
            "",
            "Description must be between 10 and 2000 characters.");
    }

    if (!Request.Form.ContainsKey("priority") ||
        !Enum.IsDefined(typeof(TicketPriority), priority))
    {
        ModelState.AddModelError(
            "",
            "Invalid ticket priority.");
    }

    if (category != "Hardware" &&
        category != "Software" &&
        category != "Network" &&
        category != "Account" && category != "Other")
    {
        ModelState.AddModelError(
            "",
            "Invalid ticket category.");
    }

    if (!ModelState.IsValid)
        return View(ticket);

    ticket.Title = title.Trim();
    ticket.Description = description.Trim();
    ticket.Priority = priority;
    ticket.Category = category;

    try
    {
        _context.SaveChanges();

        _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

        TempData["SuccessMessage"] =
            "Ticket updated successfully.";

        return RedirectToAction("MyTickets");
    }
    catch (DbUpdateException)
    {
        ModelState.AddModelError(
            "",
            "Error updating ticket.");

        return View(ticket);
    }
}
    
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult DeleteTicket(int id)
{
    var access = CheckAccess();
    if (access != null)
        return access;

    int userId = HttpContext.Session
        .GetInt32("UserId")!.Value;

    var ticket = _context.Tickets
        .FirstOrDefault(t =>
            t.TicketId == id &&
            t.UserId == userId);

    if (ticket == null)
        return NotFound(
            "Ticket does not exist or does not belong to you.");

    if (ticket.Status != TicketStatus.Open)
    {
        TempData["ErrorMessage"] =
            "Only open tickets can be deleted.";

        return RedirectToAction("MyTickets");
    }

    try
    {
        _context.Tickets.Remove(ticket);
        _context.SaveChanges();

        _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

        TempData["SuccessMessage"] =
            "Ticket deleted successfully.";

        return RedirectToAction("MyTickets");
    }
    catch (DbUpdateException)
    {
        TempData["ErrorMessage"] =
            "Error deleting ticket.";

        return RedirectToAction("MyTickets");
    }
}

                }
    
    
    
    
    
}