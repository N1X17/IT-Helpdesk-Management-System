using System.Data;
using ITHMS.Models.Enums;
using Microsoft.Data.SqlClient;

namespace ITHMS.Services
{
    public class TicketRow
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public string CreatedByName { get; set; } = "";
        public int? AssignedTechnicianId { get; set; }
        public string? TechnicianName { get; set; }
    }

    public class CommentRow
    {
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public string AuthorName { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }

    public class TicketSql
    {
        private readonly string _connStr;

        public TicketSql(IConfiguration config)
        {
            _connStr = config.GetConnectionString("HelpdeskDb")
                ?? throw new InvalidOperationException("Connection string 'HelpdeskDb' was not found.");
        }

        public SqlConnection CreateConnection() => new SqlConnection(_connStr);

        //SELECT one ticket. If technicianId is given, only returns it when assigned to that technician.
        public TicketRow? GetTicket(int ticketId, int? technicianId = null)
        {
            const string sql = @"
                SELECT t.TicketId, t.Title, t.Description, t.Category, t.Priority, t.Status,
                       t.CreatedAt, t.UserId, u.FullName, t.AssignedTechnicianId, tech.FullName
                FROM dbo.Tickets t
                JOIN dbo.Users u ON t.UserId = u.UserId
                LEFT JOIN dbo.Users tech ON t.AssignedTechnicianId = tech.UserId
                WHERE t.TicketId = @TicketId
                  AND (@TechId IS NULL OR t.AssignedTechnicianId = @TechId)";

            using var conn = CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value = ticketId;
            cmd.Parameters.Add("@TechId", SqlDbType.Int).Value = (object?)technicianId ?? DBNull.Value;
            conn.Open();

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new TicketRow
            {
                TicketId = r.GetInt32(0),
                Title = r.GetString(1),
                Description = r.GetString(2),
                Category = r.GetString(3),
                Priority = (TicketPriority)r.GetInt32(4),
                Status = (TicketStatus)r.GetInt32(5),
                CreatedAt = r.GetDateTimeOffset(6).LocalDateTime,
                UserId = r.GetInt32(7),
                CreatedByName = r.GetString(8),
                AssignedTechnicianId = r.IsDBNull(9) ? null : r.GetInt32(9),
                TechnicianName = r.IsDBNull(10) ? null : r.GetString(10)
            };
        }

        //SELECT comments of a ticket.
        public List<CommentRow> GetComments(int ticketId)
        {
            const string sql = @"
                SELECT c.CommentId, c.UserId, u.FullName, c.Message, c.CreatedAt
                FROM dbo.TicketComments c
                JOIN dbo.Users u ON c.UserId = u.UserId
                WHERE c.TicketId = @TicketId
                ORDER BY c.CreatedAt, c.CommentId";

            var list = new List<CommentRow>();
            using var conn = CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value = ticketId;
            conn.Open();

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new CommentRow
                {
                    CommentId = r.GetInt32(0),
                    UserId = r.GetInt32(1),
                    AuthorName = r.GetString(2),
                    Message = r.GetString(3),
                    CreatedAt = r.GetDateTimeOffset(4).LocalDateTime
                });
            }
            return list;
        }

        //INSERT a comment.
        public void AddComment(int ticketId, int userId, string message)
        {
            const string sql = @"
                INSERT INTO dbo.TicketComments (TicketId, UserId, Message)
                VALUES (@TicketId, @UserId, @Message)";

            using var conn = CreateConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@TicketId", SqlDbType.Int).Value = ticketId;
            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000).Value = message;
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        //SELECT all technicians (for the assignment dropdown).
        public List<(int Id, string Name)> GetTechnicians()
        {
            var list = new List<(int Id, string Name)>();
            using var conn = CreateConnection();
            using var cmd = new SqlCommand("SELECT UserId, FullName FROM dbo.Users WHERE Role = 1 ORDER BY FullName", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add((r.GetInt32(0), r.GetString(1)));
            return list;
        }
    }
}