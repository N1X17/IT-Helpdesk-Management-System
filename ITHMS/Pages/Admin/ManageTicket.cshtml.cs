
using ITHMS.Data;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Pages.Admin
{
    public class ManageTicketModel : PageModel
    {
        private const string FilterCookieName = "PreferredTicketStatus";

        private readonly HelpdeskDbContext _context;
        private readonly IMemoryCache _cache;

        public ManageTicketModel(
            HelpdeskDbContext context,
            IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public List<TicketRow> Tickets { get; set; } = new();
        public List<(int Id, string Name)> Technicians { get; set; } = new();
        public bool FilterFromCookie { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public TicketStatus? FilterStatus { get; set; }

        [BindProperty(SupportsGet = true)]
        public TicketPriority? FilterPriority { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null)
                return denied;

            if (Request.Query.ContainsKey("FilterStatus"))
            {
                if (FilterStatus.HasValue)
                {
                    Response.Cookies.Append(
                        FilterCookieName,
                        ((int)FilterStatus.Value).ToString(),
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
                Request.Cookies.TryGetValue(
                    FilterCookieName, out var saved) &&
                int.TryParse(saved, out var value) &&
                Enum.IsDefined(typeof(TicketStatus), value))
            {
                FilterStatus = (TicketStatus)value;
                FilterFromCookie = true;
            }

            LoadData();
            return Page();
        }

        public IActionResult OnPostUpdate(
            int id,
            int? assignedTechnicianId,
            int status,
            int priority)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null)
                return denied;

            if (!ModelState.IsValid || id <= 0 ||
                !Request.Form.ContainsKey("status") ||
                !Request.Form.ContainsKey("priority") ||
                !Request.Form.ContainsKey("assignedTechnicianId"))
            {
                ErrorMessage = "Invalid form input.";
                return RedirectToPage();
            }

            if (status < 0 || status > 3 ||
                priority < 0 || priority > 3)
            {
                ErrorMessage = "Invalid status or priority value.";
                return RedirectToPage();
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
                        ErrorMessage =
                            "The selected user is not a technician.";
                        return RedirectToPage();
                    }
                }

                var ticket = _context.Tickets
                    .FirstOrDefault(t => t.TicketId == id);

                if (ticket == null)
                {
                    ErrorMessage = "Ticket not found.";
                }
                else
                {
                    ticket.Status = (TicketStatus)status;
                    ticket.Priority = (TicketPriority)priority;
                    ticket.AssignedTechnicianId = assignedTechnicianId;

                    _context.SaveChanges();

                    _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

                    SuccessMessage =
                        $"Ticket #{id} was updated successfully.";
                }
            }
            catch (Exception ex) when (
                ex is DbUpdateException ||
                ex is Microsoft.Data.SqlClient.SqlException)
            {
                ErrorMessage =
                    "A database error occurred while updating the ticket.";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null)
                return denied;

            if (!ModelState.IsValid || id <= 0)
            {
                ErrorMessage = "Invalid ticket ID.";
                return RedirectToPage();
            }

            try
            {
                var ticket = _context.Tickets
                    .FirstOrDefault(t => t.TicketId == id);

                if (ticket == null)
                {
                    ErrorMessage = "Ticket not found.";
                }
                else
                {
                    _context.Tickets.Remove(ticket);
                    _context.SaveChanges();

                    _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);

                    SuccessMessage = $"Ticket #{id} was deleted.";
                }
            }
            catch (DbUpdateException)
            {
                ErrorMessage =
                    "A database error occurred while deleting the ticket.";
            }

            return RedirectToPage();
        }

        private void LoadData()
        {
            try
            {
                var query = _context.Tickets.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                {
                    string term = SearchTerm.Trim();

                    query = query.Where(t =>
                        t.Title.Contains(term) ||
                        t.Description.Contains(term));
                }

                if (FilterStatus.HasValue)
                {
                    query = query.Where(t =>
                        t.Status == FilterStatus.Value);
                }

                if (FilterPriority.HasValue)
                {
                    query = query.Where(t =>
                        t.Priority == FilterPriority.Value);
                }

                Tickets = (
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

                Technicians = _context.Users
                    .AsNoTracking()
                    .Where(u => u.Role == UserRole.Technician)
                    .OrderBy(u => u.FullName)
                    .Select(u => new { u.UserId, u.FullName })
                    .ToList()
                    .Select(u => (Id: u.UserId, Name: u.FullName))
                    .ToList();
            }
            catch (Exception ex) when (
                ex is Microsoft.Data.SqlClient.SqlException ||
                ex is InvalidOperationException)
            {
                ModelState.AddModelError(
                    "",
                    "Could not load tickets from the database.");
            }
        }
    }
}
