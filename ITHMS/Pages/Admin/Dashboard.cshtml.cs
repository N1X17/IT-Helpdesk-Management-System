using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace ITHMS.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly TicketSql _db;
        private readonly IMemoryCache _cache;
        private readonly HelpdeskAppState _appState;

        public DashboardModel(TicketSql db, IMemoryCache cache, HelpdeskAppState appState)
        {
            _db = db;
            _cache = cache;
            _appState = appState;
        }

        public record DashboardStats(int Total, int Open, int Resolved, int Users);

        public DashboardStats Stats { get; set; } = new(0, 0, 0, 0);
        public bool FromCache { get; set; }
        public int TotalVisits { get; set; }
        public string Announcement { get; set; } = "";

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null) return denied;

            //Application state
            TotalVisits = _appState.RecordDashboardVisit();
            Announcement = _appState.Announcement;

            //Cache state
            if (_cache.TryGetValue(HelpdeskAppState.AdminStatsCacheKey, out DashboardStats? cached) && cached != null)
            {
                Stats = cached;
                FromCache = true;
            }
            else
            {
                try
                {
                    Stats = LoadStatsFromSql();
                    _cache.Set(HelpdeskAppState.AdminStatsCacheKey, Stats, TimeSpan.FromSeconds(30));
                }
                catch (SqlException)
                {
                    ModelState.AddModelError("", "Could not load statistics from the database.");
                }
            }

            return Page();
        }

        private DashboardStats LoadStatsFromSql()
        {
            const string sql = @"
                SELECT (SELECT COUNT(*) FROM dbo.Tickets),
                       (SELECT COUNT(*) FROM dbo.Tickets WHERE Status = 0),
                       (SELECT COUNT(*) FROM dbo.Tickets WHERE Status = 2),
                       (SELECT COUNT(*) FROM dbo.Users)";

            using var conn = _db.CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            r.Read();
            return new DashboardStats(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3));
        }
    }
}