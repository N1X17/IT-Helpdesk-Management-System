
using ITHMS.Data;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly HelpdeskDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly HelpdeskAppState _appState;

        public DashboardModel(
            HelpdeskDbContext context,
            IMemoryCache cache,
            HelpdeskAppState appState)
        {
            _context = context;
            _cache = cache;
            _appState = appState;
        }

        public record DashboardStats(
            int Total,
            int Open,
            int Resolved,
            int Users
        );

        public DashboardStats Stats { get; set; } = new(0, 0, 0, 0);
        public bool FromCache { get; set; }
        public int TotalVisits { get; set; }
        public string Announcement { get; set; } = "";

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 2);
            if (denied != null)
                return denied;

            TotalVisits = _appState.RecordDashboardVisit();
            Announcement = _appState.Announcement;

            if (_cache.TryGetValue(
                    HelpdeskAppState.AdminStatsCacheKey,
                    out DashboardStats? cached) && cached != null)
            {
                Stats = cached;
                FromCache = true;
            }
            else
            {
                try
                {
                    Stats = LoadStatsFromEf();

                    _cache.Set(
                        HelpdeskAppState.AdminStatsCacheKey,
                        Stats,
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

            return Page();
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
    }
}
