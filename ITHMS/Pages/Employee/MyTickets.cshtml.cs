using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models;
using Microsoft.Data.SqlClient;
using ITHMS.Models.Enums;
using System.Data;

namespace ITHMS.Pages.Employee
{
    public class MyTicketsModel : PageModel
    {
        public List<Ticket> Tickets = new List<Ticket>();
        public string? Message { get; set; }
        private readonly TicketSql _db;

        public MyTicketsModel(TicketSql db)
        {
            _db = db;
        }

        public void OnGet()
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            if (currentUserId == null)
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
                using (SqlConnection conn = _db.CreateConnection())
                {
                    string sql = @"SELECT TicketId, Title, Description, Category, Priority, Status, CreatedAt, UserId, AssignedTechnicianId
                                   FROM dbo.Tickets WHERE UserId = @UserId ORDER BY TicketId DESC;";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@UserId", currentUserId.Value);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        Ticket ticket = new Ticket
                        {
                            TicketId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.GetString(2),
                            Category = reader.GetString(3),
                            Priority = (TicketPriority)reader.GetInt32(4),
                            Status = (TicketStatus)reader.GetInt32(5),
                            CreatedAt = reader.GetDateTimeOffset(6).LocalDateTime,
                            UserId = reader.GetInt32(7),
                            AssignedTechnicianId = reader.IsDBNull(8)? null: reader.GetInt32(8) //might not be assigned
                        };
                        Tickets.Add(ticket);
                    }
                    reader.Close();
                }
            }
            catch (SqlException)
            {
                Tickets.Clear();
                Message = "Error retrieving tickets";
            }
        }
    }
}
