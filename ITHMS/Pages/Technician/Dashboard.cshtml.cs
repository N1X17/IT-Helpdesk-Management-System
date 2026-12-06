using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ITHMS.Pages.Technician
{
    public class DashboardModel : PageModel
    {
        private readonly TicketSql _db;
        private readonly HelpdeskAppState _appState;

        public DashboardModel(TicketSql db, HelpdeskAppState appState)
        {
            _db = db;
            _appState = appState;
        }

        public int AssignedCount { get; set; }
        public int InProgressCount { get; set; }
        public int ResolvedCount { get; set; }
        public int TotalVisits { get; set; }
        public string Announcement { get; set; } = "";

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 1);
            if (denied != null) return denied;

            int techId = HttpContext.Session.GetInt32("UserId")!.Value;

            // Application State (shared with the admin dashboard)
            TotalVisits = _appState.RecordDashboardVisit();
            Announcement = _appState.Announcement;

            try
            {
                const string sql = @"
                    SELECT COUNT(*),
                           ISNULL(SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END), 0),
                           ISNULL(SUM(CASE WHEN Status = 2 THEN 1 ELSE 0 END), 0)
                    FROM dbo.Tickets
                    WHERE AssignedTechnicianId = @UserId";

                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = techId;
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    AssignedCount = r.GetInt32(0);
                    InProgressCount = r.GetInt32(1);
                    ResolvedCount = r.GetInt32(2);
                }
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Could not load statistics from the database.");
            }

            return Page();
        }
    }
}