
using ITHMS.Data;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using ITHMS.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace ITHMS.Controllers

{
    public class AdminController : Controller
    {
        private readonly HelpdeskDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly HelpdeskAppState _appState;

        public AdminController(
            HelpdeskDbContext context,
            IMemoryCache cache,
            HelpdeskAppState appState)
        {
            _context = context;
            _cache = cache;
            _appState = appState;
        }

        private IActionResult? CheckAccess()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            int? role = HttpContext.Session.GetInt32("UserRole");

            if (userId == null)
                return Redirect("/Account/Login");

            if (role != (int)UserRole.Administrator)
                return Redirect("/Account/AccessDenied");

            return null;
        }

        public record DashboardStats(
            int Total,
            int Open,
            int Resolved,
            int Users
        );

        [HttpGet]
        public IActionResult Dashboard()
        {
            var access = CheckAccess();
            if (access != null) return access;

            ViewBag.TotalVisits = _appState.RecordDashboardVisit();
            ViewBag.Announcement = _appState.Announcement;

            DashboardStats stats = new(0, 0, 0, 0);
            bool fromCache = false;

            if (_cache.TryGetValue(
                    HelpdeskAppState.AdminStatsCacheKey,
                    out DashboardStats? cached) && cached != null)
            {
                stats = cached;
                fromCache = true;
            }
            else
            {
                try
                {
                    stats = LoadStatsFromEf();

                    _cache.Set(
                        HelpdeskAppState.AdminStatsCacheKey,
                        stats,
                        TimeSpan.FromSeconds(30)
                    );
                }
                catch (Exception ex) when (
                    ex is Microsoft.Data.SqlClient.SqlException ||
                    ex is InvalidOperationException)
                {
                    ModelState.AddModelError(
                        "",
                        "Could not load statistics from the database."
                    );
                }
            }

            ViewBag.Stats = stats;
            ViewBag.FromCache = fromCache;

            return View();
        }

        private DashboardStats LoadStatsFromEf()
        {
            int total = _context.Tickets.Count();

            int open = _context.Tickets.Count(
                t => (int)t.Status == 0
            );

            int resolved = _context.Tickets.Count(
                t => (int)t.Status == 2
            );

            int users = _context.Users.Count();

            return new DashboardStats(
                total,
                open,
                resolved,
                users
            );
        }
        
            
    private const string FilterCookieName = "PreferredTicketStatus";

    [HttpGet]
    public IActionResult ManageTicket(
        string? searchTerm,
        TicketStatus? filterStatus,
        TicketPriority? filterPriority)
    {
        var access = CheckAccess();
        if (access != null) return access;

        if (Request.Query.ContainsKey("filterStatus"))
        {
            if (filterStatus.HasValue)
            {
                Response.Cookies.Append(
                    FilterCookieName,
                    ((int)filterStatus.Value).ToString(),
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(30),
                        HttpOnly = true,
                        IsEssential = true
                    });
            }
            else
            {
                Response.Cookies.Delete(FilterCookieName);
            }
        }
        else if (
            Request.Cookies.TryGetValue(FilterCookieName, out var saved) &&
            int.TryParse(saved, out int value) &&
            Enum.IsDefined(typeof(TicketStatus), value))
        {
            filterStatus = (TicketStatus)value;
            ViewBag.FilterFromCookie = true;
        }

        ViewBag.SearchTerm = searchTerm;
        ViewBag.FilterStatus = filterStatus;
        ViewBag.FilterPriority = filterPriority;

        var query = _context.Tickets.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim();

            query = query.Where(t =>
                t.Title.Contains(term) ||
                t.Description.Contains(term));
        }

        if (filterStatus.HasValue)
            query = query.Where(t => t.Status == filterStatus.Value);

        if (filterPriority.HasValue)
            query = query.Where(t => t.Priority == filterPriority.Value);

        ViewBag.Tickets = (
            from t in query
            join u in _context.Users.AsNoTracking()
                on t.UserId equals u.UserId
            orderby t.TicketId descending
            select new TicketRow
            {
                TicketId = t.TicketId,
                Title = t.Title,
                Status = t.Status,
                Priority = t.Priority,
                AssignedTechnicianId = t.AssignedTechnicianId,
                CreatedByName = u.FullName
            }
        ).ToList();

        ViewBag.Technicians = _context.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Technician)
            .OrderBy(u => u.FullName)
            .Select(u => new { u.UserId, u.FullName })
            .ToList()
            .Select(u => (Id: u.UserId, Name: u.FullName))
            .ToList();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateTicket(
        int id,
        int? assignedTechnicianId,
        int status,
        int priority)
    {
        var access = CheckAccess();
        if (access != null) return access;

        if (!ModelState.IsValid || id <= 0 ||
            !Request.Form.ContainsKey("status") ||
            !Request.Form.ContainsKey("priority") ||
            !Request.Form.ContainsKey("assignedTechnicianId"))
        {
            TempData["ErrorMessage"] = "Invalid form input.";
            return RedirectToAction("ManageTicket");
        }

        if (!Enum.IsDefined(typeof(TicketStatus), status) ||
            !Enum.IsDefined(typeof(TicketPriority), priority))
        {
            TempData["ErrorMessage"] = "Invalid status or priority value.";
            return RedirectToAction("ManageTicket");
        }

        try
        {
            if (assignedTechnicianId.HasValue)
            {
                bool isTechnician = _context.Users.Any(u =>
                    u.UserId == assignedTechnicianId.Value &&
                    u.Role == UserRole.Technician);

                if (!isTechnician)
                {
                    TempData["ErrorMessage"] =
                        "The selected user is not a technician.";

                    return RedirectToAction("ManageTicket");
                }
            }

            var ticket = _context.Tickets
                .FirstOrDefault(t => t.TicketId == id);

            if (ticket == null)
            {
                TempData["ErrorMessage"] = "Ticket not found.";
            }
            else
            {
                ticket.Status = (TicketStatus)status;
                ticket.Priority = (TicketPriority)priority;
                ticket.AssignedTechnicianId = assignedTechnicianId;

                _context.SaveChanges();

                _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

                TempData["SuccessMessage"] =
                    $"Ticket #{id} was updated successfully.";
            }
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "A database error occurred while updating the ticket.";
        }

        return RedirectToAction("ManageTicket");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteTicket(int id)
    {
        var access = CheckAccess();
        if (access != null) return access;

        if (id <= 0)
        {
            TempData["ErrorMessage"] = "Invalid ticket ID.";
            return RedirectToAction("ManageTicket");
        }

        try
        {
            var ticket = _context.Tickets
                .FirstOrDefault(t => t.TicketId == id);

            if (ticket == null)
            {
                TempData["ErrorMessage"] = "Ticket not found.";
            }
            else
            {
                _context.Tickets.Remove(ticket);
                _context.SaveChanges();

                _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

                TempData["SuccessMessage"] =
                    $"Ticket #{id} was deleted.";
            }
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "A database error occurred while deleting the ticket.";
        }

        return RedirectToAction("ManageTicket");
    }
    
[HttpGet]
public IActionResult ManageUsers(
    string? searchTerm,
    UserRole? filterRole)
{
    var access = CheckAccess();
    if (access != null) return access;

    ViewBag.SearchTerm = searchTerm;
    ViewBag.FilterRole = filterRole;

    LoadUsersForView(searchTerm, filterRole);

    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult CreateUser(
    [Required(ErrorMessage = "Full Name is required")]
    [StringLength(80)]
    string? fullName,

    [Required(ErrorMessage = "Email is required")]
    [StringLength(120)]
    [EmailAddress]
    string? email,

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    string? password,

    UserRole role)
{
    var access = CheckAccess();
    if (access != null) return access;

    if (!Enum.IsDefined(typeof(UserRole), role))
        ModelState.AddModelError("", "Invalid user role");

    if (!ModelState.IsValid)
    {
        LoadUsersForView();
        return View("ManageUsers");
    }

    email = email!.Trim();
    fullName = fullName!.Trim();

    if (_context.Users.Any(u => u.Email == email))
    {
        ModelState.AddModelError(
            "email",
            "This email is already registered.");

        LoadUsersForView();
        return View("ManageUsers");
    }

    string username = email.Split('@')[0];

    if (_context.UserAccounts.Any(a => a.Username == username))
    {
        ModelState.AddModelError(
            "email",
            "This username is already taken.");

        LoadUsersForView();
        return View("ManageUsers");
    }

    try
    {
        User user = new User
        {
            FullName = fullName,
            Email = email,
            Role = role
        };

        var hasher = new PasswordHasher<User>();
        string hash = hasher.HashPassword(user, password!);

        using (var transaction = _context.Database.BeginTransaction())
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            UserAccount account = new UserAccount
            {
                UserId = user.UserId,
                Username = username,
                Email = email,
                PasswordHash = hash
            };

            _context.UserAccounts.Add(account);
            _context.SaveChanges();

            transaction.Commit();
        }

        _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

        TempData["SuccessMessage"] =
            "User created successfully.";

        return RedirectToAction("ManageUsers");
    }
    catch (DbUpdateException)
    {
        ModelState.AddModelError(
            "",
            "Unable to create user. Please try again!");

        LoadUsersForView();
        return View("ManageUsers");
    }
}

private void LoadUsersForView(
    string? searchTerm = null,
    UserRole? filterRole = null)
{
    try
    {
        var query = _context.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            string term = searchTerm.Trim().ToLower();

            query = query.Where(u =>
                u.FullName.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term));
        }

        if (filterRole.HasValue)
        {
            query = query.Where(u =>
                u.Role == filterRole.Value);
        }

        ViewBag.Users = query
            .OrderBy(u => u.UserId)
            .ToList();
    }
    catch (Exception ex) when (
        ex is Microsoft.Data.SqlClient.SqlException ||
        ex is InvalidOperationException)
    {
        ViewBag.Users = new List<User>();

        ModelState.AddModelError(
            "",
            "Unable to retrieve users from database");
    }
}

[HttpGet]
public IActionResult TicketDetails(int id)
{
    var access = CheckAccess();
    if (access != null) return access;

    LoadTicketDetails(id);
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
    if (access != null) return access;

    LoadTicketDetails(id);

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

    try
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;

        TicketComment comment = new TicketComment
        {
            TicketId = id,
            UserId = userId,
            Message = message!.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.TicketComments.Add(comment);
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Comment added successfully.";

        return RedirectToAction("TicketDetails", new { id });
    }
    catch (DbUpdateException)
    {
        ModelState.AddModelError(
            "",
            "A database error occurred. Please try again.");

        return View("TicketDetails");
    }
}

private void LoadTicketDetails(int id)
{
    ViewBag.Ticket = null;
    ViewBag.Comments = new List<CommentRow>();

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
