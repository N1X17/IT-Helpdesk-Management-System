using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Services;
using Microsoft.Data.SqlClient;

namespace ITHMS.Pages.Employee
{
    public class DashboardModel : PageModel
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public string? Message { get; set; }
        private readonly TicketSql _db;

        public DashboardModel(TicketSql db)
        {
            _db = db;
        }

        public void OnGet()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                Response.Redirect("/Account/Login");
                return;
            }
            if (HttpContext.Session.GetInt32("UserRole") != 0)
            {
                Response.Redirect("/Account/AccessDenied");
                return;
            }

            try
            {
                using(SqlConnection conn = _db.CreateConnection())
                {
                    string sql = @"SELECT COUNT(*), COUNT(CASE WHEN Status = 0 THEN 1 END),
                                    COUNT (CASE WHEN Status = 2 THEN 1 END)
                                    FROM dbo.Tickets WHERE UserId = @userId;";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        TotalTickets = reader.GetInt32(0);
                        OpenTickets = reader.GetInt32(1);
                        ResolvedTickets = reader.GetInt32(2);
                    }
                    reader.Close();

                }
            }
            catch (SqlException)
            {
                Message = "Error retrieving tickets statistis";
            }
        }
    }
}
