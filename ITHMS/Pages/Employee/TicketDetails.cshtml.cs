using ITHMS.Models;
using ITHMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ITHMS.Models.Enums;
using Microsoft.Data.SqlClient;

namespace ITHMS.Pages.Employee
{
    public class TicketDetailsModel : PageModel
    {
        public Ticket? Ticket { get; set; }
        public string? Message { get; set; }
        public List<CommentRow> Comments = new List<CommentRow>();
        private readonly TicketSql _db;

        public TicketDetailsModel(TicketSql db)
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

            if (!int.TryParse(Request.Query["id"], out int id))
            {
                ModelState.AddModelError("", "Invalid ticket ID");
                return;
            }

            try
            {
                using(SqlConnection conn = _db.CreateConnection())
                {
                    string sql = @"SELECT TicketId, Title, Description, Category, Priority, Status, CreatedAt, UserId, AssignedTechnicianId
                                   FROM dbo.Tickets WHERE TicketId = @TicketId AND UserId = @UserId;";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TicketId", id);
                    cmd.Parameters.AddWithValue("@UserId", currentUserId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        Ticket = new Ticket
                        {
                            TicketId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.GetString(2),
                            Category = reader.GetString(3),
                            Priority = (TicketPriority)reader.GetInt32(4),
                            Status = (TicketStatus)reader.GetInt32(5),
                            CreatedAt = reader.GetDateTimeOffset(6).LocalDateTime,
                            UserId = reader.GetInt32(7),
                            AssignedTechnicianId = reader.IsDBNull(8)? null: reader.GetInt32(8)
                        };
                    }
                    reader.Close();
                }
                if(Ticket == null)
                {
                    Message = "Ticket does not exist or does not belong to you";
                    return;
                }
                Comments = _db.GetComments(id);
            }
            catch (SqlException)
            {
                Ticket = null;
                Comments.Clear();
                Message = "Error retrieving ticket details";
            }
        }

    }
}
