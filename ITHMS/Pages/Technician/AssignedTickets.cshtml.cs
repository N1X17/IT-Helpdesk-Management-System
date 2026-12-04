using System.Data;
using ITHMS.Models.Enums;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace ITHMS.Pages.Technician
{
    public class AssignedTicketsModel : PageModel
    {
        private readonly TicketSql _db;

        public AssignedTicketsModel(TicketSql db)
        {
            _db = db;
        }

        public List<TicketRow> Tickets { get; set; } = new();

        public IActionResult OnGet()
        {
            var denied = AccessGuard.Require(this, 1);
            if (denied != null) return denied;

            int techId = HttpContext.Session.GetInt32("UserId")!.Value;

            try
            {
                const string sql = @"
                    SELECT TicketId, Title, Category, Priority, Status, CreatedAt
                    FROM dbo.Tickets
                    WHERE AssignedTechnicianId = @UserId
                    ORDER BY CreatedAt DESC, TicketId DESC";

                using var conn = _db.CreateConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = techId;
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Tickets.Add(new TicketRow
                    {
                        TicketId = r.GetInt32(0),
                        Title = r.GetString(1),
                        Category = r.GetString(2),
                        Priority = (TicketPriority)r.GetInt32(3),
                        Status = (TicketStatus)r.GetInt32(4),
                        CreatedAt = r.GetDateTimeOffset(5).LocalDateTime
                    });
                }
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Could not load your tickets from the database.");
            }

            return Page();
        }
    }
}