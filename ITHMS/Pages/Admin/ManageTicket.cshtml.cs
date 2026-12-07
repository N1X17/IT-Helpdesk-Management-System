using System.Data;
using System.Text;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Pages.Admin
{
    public class ManageTicketModel : PageModel
    {
        private const string FilterCookieName = "PreferredTicketStatus";

        private readonly TicketSql _db;
        private readonly IMemoryCache _cache;

        public ManageTicketModel(TicketSql db, IMemoryCache cache)
        {
            _db = db;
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

        //TempData: one-time messages after POST -> Redirect
        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null) return denied;

            //Cookie: remember the preferred status filter on the client machine
            if (Request.Query.ContainsKey("FilterStatus"))
            {
                if (FilterStatus.HasValue)
                {
                    Response.Cookies.Append(FilterCookieName, ((int)FilterStatus.Value).ToString(),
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
            else if (Request.Cookies.TryGetValue(FilterCookieName, out var saved)
                     && int.TryParse(saved, out var value)
                     && Enum.IsDefined(typeof(TicketStatus), value))
            {
                FilterStatus = (TicketStatus)value;
                FilterFromCookie = true;
            }

            LoadData();
            return Page();
        }

        public IActionResult OnPostUpdate(int id, int? assignedTechnicianId, int status, int priority)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null) return denied;

            if (!ModelState.IsValid || id <= 0 ||
                !Request.Form.ContainsKey("status") ||
                !Request.Form.ContainsKey("priority") ||
                !Request.Form.ContainsKey("assignedTechnicianId"))
            {
                ErrorMessage = "Invalid form input.";
                return RedirectToPage();
            }

            if (status < 0 || status > 3 || priority < 0 || priority > 3)
            {
                ErrorMessage = "Invalid status or priority value.";
                return RedirectToPage();
            }

            try
            {
                using var conn = _db.CreateConnection();
                conn.Open();

                //technician(role = 1)
                if (assignedTechnicianId.HasValue)
                {
                    using var check = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.Users WHERE UserId = @TechId AND Role = 1", conn);
                    check.Parameters.Add("@TechId", SqlDbType.Int).Value = assignedTechnicianId.Value;
                    if ((int)check.ExecuteScalar()! == 0)
                    {
                        ErrorMessage = "The selected user is not a technician.";
                        return RedirectToPage();
                    }
                }

                //UPDATE
                const string sql = @"
                    UPDATE dbo.Tickets
                    SET Status = @Status, Priority = @Priority, AssignedTechnicianId = @TechnicianId
                    WHERE TicketId = @TicketId";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status;
                cmd.Parameters.Add("@Priority", SqlDbType.Int).Value = priority;
                cmd.Parameters.Add("@TechnicianId", SqlDbType.Int).Value = (object?)assignedTechnicianId ?? DBNull.Value;
                cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value = id;

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    ErrorMessage = "Ticket not found.";
                }
                else
                {
                    _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
                    SuccessMessage = $"Ticket #{id} was updated successfully.";
                }
            }
            catch (SqlException)
            {
                ErrorMessage = "A database error occurred while updating the ticket.";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null) return denied;
            if (!ModelState.IsValid || id <= 0)
            {
                ErrorMessage = "Invalid ticket ID.";
                return RedirectToPage();
            }
            try
            {
                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand("DELETE FROM dbo.Tickets WHERE TicketId = @TicketId", conn);
                cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value = id;
                conn.Open();

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                {
                    ErrorMessage = "Ticket not found.";
                }
                else
                {
                    _cache.Remove(HelpdeskAppState.AdminStatsCacheKey);
                    SuccessMessage = $"Ticket #{id} was deleted.";
                }
            }
            catch (SqlException)
            {
                ErrorMessage = "A database error occurred while deleting the ticket.";
            }

            return RedirectToPage();
        }

        private void LoadData()
        {
            try
            {
                //SELECT from the multi-table view
                var sql = new StringBuilder(@"
                    SELECT TicketId, Title, Status, Priority, AssignedTechnicianId, CreatedByName
                    FROM dbo.vw_TicketSummary
                    WHERE 1 = 1");

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    sql.Append(" AND (Title LIKE @Search OR Description LIKE @Search)");
                if (FilterStatus.HasValue)
                    sql.Append(" AND Status = @Status");
                if (FilterPriority.HasValue)
                    sql.Append(" AND Priority = @Priority");
                sql.Append(" ORDER BY TicketId DESC");

                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(sql.ToString(), conn);

                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 120).Value = "%" + SearchTerm.Trim() + "%";
                if (FilterStatus.HasValue)
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = (int)FilterStatus.Value;
                if (FilterPriority.HasValue)
                    cmd.Parameters.Add("@Priority", SqlDbType.Int).Value = (int)FilterPriority.Value;

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        Tickets.Add(new TicketRow
                        {
                            TicketId = r.GetInt32(0),
                            Title = r.GetString(1),
                            Status = (TicketStatus)r.GetInt32(2),
                            Priority = (TicketPriority)r.GetInt32(3),
                            AssignedTechnicianId = r.IsDBNull(4) ? null : r.GetInt32(4),
                            CreatedByName = r.GetString(5)
                        });
                    }
                }

                Technicians = _db.GetTechnicians();
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Could not load tickets from the database.");
            }
        }
    }
}