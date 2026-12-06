
using System.Threading;

namespace ITHMS.Services
{
    public sealed class HelpdeskAppState
    {
        public const string AdminStatsCacheKey = "AdminDashboardStats";

        private int _dashboardVisits;

        public int RecordDashboardVisit() => Interlocked.Increment(ref _dashboardVisits);
        public int DashboardVisits => Volatile.Read(ref _dashboardVisits);
        public string Announcement => "ITHMS helpdesk is available.";
    }
}